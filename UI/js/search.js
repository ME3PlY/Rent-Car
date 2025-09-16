let currentPage = 1;
const itemsPerPage = 6;
let totalItems = 0;
let results = []; 

async function search() {
    const pickupDate = document.getElementById('pickup-date').value;
    const returnDate = document.getElementById('return-date').value;
    const yearFilter = document.getElementById('year-filter').value;

    const queryParams = new URLSearchParams();
    if (pickupDate) queryParams.append('startDate', pickupDate);
    if (returnDate) queryParams.append('endDate', returnDate);
    if (yearFilter && yearFilter !== "Semua Tahun") queryParams.append('Year', yearFilter);

    const apiUrl = `http://localhost:5082/api/Car/filter?${queryParams.toString()}`;

    try {
        const response = await fetch(apiUrl, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        });
        if (!response.ok) {
            throw new Error('Failed to fetch data');
        }

        const data = await response.json();
        results = data.data; 
        totalItems = results.length; 
        currentPage = 1; 
        displayResults(); 
        updatePagination();
    } catch (error) {
        console.error('Error fetching data:', error);
    }
}

function displayResults() {
    const resultsContainer = document.getElementById('results');
    resultsContainer.innerHTML = '';

    const startIndex = (currentPage - 1) * itemsPerPage;
    const endIndex = startIndex + itemsPerPage;
    const paginatedResults = results.slice(startIndex, endIndex);

    paginatedResults.forEach(car => {
        const carDiv = document.createElement('div');
        carDiv.className = 'car-result';

        car.car_status = car.car_status ? "Gak Bisa" : "Sewa";

        carDiv.innerHTML = `
            <img src="${car.car_image_link}" alt="${car.car_name}" width="200">
            <h3>${car.car_name}</h3>
            <h4>Price per day : ${car.car_price_per_day}</h4>
            <button onclick="showCarDetails('${car.car_id}')">Status : ${car.car_status}</button>
        `;
        
        resultsContainer.appendChild(carDiv);
    });
}

function updatePagination() {
    const paginationContainer = document.getElementById('pagination');
    paginationContainer.innerHTML = '';
    const totalPages = Math.ceil(totalItems / itemsPerPage);
    const maxButtons = 10;
    let startPage = Math.max(1, currentPage - Math.floor(maxButtons / 2));
    let endPage = Math.min(totalPages, startPage + maxButtons - 1);

    if (endPage - startPage < maxButtons - 1) {
        startPage = Math.max(1, endPage - maxButtons + 1);
    }

    const firstButton = document.createElement('button');
    firstButton.innerHTML = '&laquo;';
    firstButton.onclick = () => {
        currentPage = 1;
        displayResults();
        updatePagination();
    };
    paginationContainer.appendChild(firstButton);

    const prevButton = document.createElement('button');
    prevButton.innerHTML = '&lsaquo;';
    prevButton.onclick = () => {
        if (currentPage > 1) {
            currentPage--;
            displayResults();
            updatePagination();
        }
    };
    paginationContainer.appendChild(prevButton);

    for (let i = startPage; i <= endPage; i++) {
        const pageButton = document.createElement('button');
        pageButton.innerText = i;
        pageButton.onclick = () => {
            currentPage = i;
            displayResults();
            updatePagination();
        };

        if (i === currentPage) {
            pageButton.classList.add('active');
        }
        paginationContainer.appendChild(pageButton);
    }

    const nextButton = document.createElement('button');
    nextButton.innerHTML = '&rsaquo;';
    nextButton.onclick = () => {
        if (currentPage < totalPages) {
            currentPage++;
            displayResults();
            updatePagination();
        }
    };
    paginationContainer.appendChild(nextButton);

    const lastButton = document.createElement('button');
    lastButton.innerHTML = '&raquo;';
    lastButton.onclick = () => {
        currentPage = totalPages;
        displayResults();
        updatePagination();
    };
    paginationContainer.appendChild(lastButton);
}

async function showCarDetails(carId) {
    const detailApiUrl = `http://localhost:5082/api/Car/detail?car_id=${carId}`;
    try {
        const response = await fetch(detailApiUrl, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error('Failed to fetch car details');
        }

        const data = await response.json();
        displayCarDetails(data.data);
    } catch (error) {
        console.error('Error fetching car details:', error);
    }
} 

function displayCarDetails(car) {
    const carDetailsContainer = document.getElementById('car-details');
    carDetailsContainer.innerHTML = `
        <img src="${car.car_image_link}" alt="${car.car_name}">
        <h3>${car.car_name}</h3>
        <p>Model: ${car.car_model}</p>
        <p>Transmission: ${car.car_transmission}</p>
        <p>Seats: ${car.car_number_of_car_seats}</p>
        <p>Customer: ${car.customer_info}</p>
        <p>Rental Period: ${car.tr_rent_date}</p>
        <p>Price per day: ${car.car_price_per_day}</p>
        <p>Total Price: ${car.tr_total_price}</p>
        <p>Status: ${car.car_status ? 'Available' : 'Not Available'}</p>
    `;
}
