document.getElementById('registrationForm').addEventListener('submit', async function(e) {
    e.preventDefault();
    
    const email = document.getElementById('email').value;
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;
    
    const errorMessage = document.getElementById('errorMessage');
    errorMessage.textContent = '';
    
    try {
        const response = await fetch('api/users/register', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                email: email,
                username: username,
                password: password
            })
        });
        
        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Registration error');
        }
        
        const userData = await response.json();
        
        // Save user data to localStorage
        localStorage.setItem('user', JSON.stringify(userData));
        
        // Redirect to file manager page
        window.location.href = 'filemanager.html';
        
    } catch (error) {
        errorMessage.textContent = 'Error during registration: ' + error.message;
        errorMessage.style.display = 'block';
    }
});

