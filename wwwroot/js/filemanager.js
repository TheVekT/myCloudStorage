let currentUser = null;
let filesList = [];

// Load user data when page loads
document.addEventListener('DOMContentLoaded', async function() {
    const userJSON = localStorage.getItem('user');
    
    if (!userJSON) {
        // If user is not authorized, redirect to registration
        window.location.href = 'index.html';
        return;
    }
    
    currentUser = JSON.parse(userJSON);
    document.getElementById('userInfo').textContent = `User: ${currentUser.username}`;
    
    // Load files from server
    await loadFilesFromServer();
});

// Load user files from server
async function loadFilesFromServer() {
    try {
        const response = await fetch(`api/files/${currentUser.user_id}`);
        
        if (!response.ok) {
            throw new Error('Error loading files');
        }
        
        const files = await response.json();
        filesList = files;
        
        // Display all files in table
        files.forEach(file => {
            addFileToTable(file);
        });
        
        displayEmptyMessage();
        
    } catch (error) {
        console.error('Error:', error.message);
        displayEmptyMessage();
    }
}

// Handle file creation form
document.getElementById('createFileForm').addEventListener('submit', async function(e) {
    e.preventDefault();
    
    const fileName = document.getElementById('fileName').value;
    const fileType = document.getElementById('fileType').value;
    const fileSize = parseInt(document.getElementById('fileSize').value);
    
    try {
        const response = await fetch('api/files', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                user_id: currentUser.user_id,
                file_name: fileName,
                file_type: fileType,
                file_size: fileSize
            })
        });
        
        if (!response.ok) {
            throw new Error('Error creating file');
        }
        
        const fileData = await response.json();
        
        // Add file to list
        filesList.push(fileData);
        
        // Add row to table
        addFileToTable(fileData);
        
        // Clear form
        document.getElementById('createFileForm').reset();
        
        // Hide "no files" message
        document.getElementById('emptyMessage').style.display = 'none';
        
    } catch (error) {
        alert('Error: ' + error.message);
    }
});

function addFileToTable(file) {
    const tableBody = document.getElementById('filesTableBody');
    const row = document.createElement('tr');
    
    const createdDate = new Date(file.created_at).toLocaleString('en-US');
    
    row.innerHTML = `
        <td>${file.file_name}</td>
        <td>${file.file_type}</td>
        <td>${file.file_size}</td>
        <td>${createdDate}</td>
    `;
    
    tableBody.appendChild(row);
}

function displayEmptyMessage() {
    const emptyMessage = document.getElementById('emptyMessage');
    const tableBody = document.getElementById('filesTableBody');
    
    if (tableBody.children.length === 0) {
        emptyMessage.style.display = 'block';
    } else {
        emptyMessage.style.display = 'none';
    }
}

