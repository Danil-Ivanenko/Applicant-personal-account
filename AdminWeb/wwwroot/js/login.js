const button = document.getElementById('testID');
const username = document.getElementById('username');
const password = document.getElementById('password');
const email = localStorage.getItem('email');
const form = document.querySelector(".login-form")
const logoutButton = document.getElementById('logoutButton');

const emailLogined = document.getElementById('nowEmail');


if (email != null)
{
    emailLogined.textContent = `Вы зашли как ${email}`
    logoutButton.style.display = '';
    form.style.display = 'none';
}

logoutButton.addEventListener('click', () => {

    localStorage.removeItem("accessToken");
    localStorage.removeItem("refreshToken");
    localStorage.removeItem("email");
    location.reload()
});

button.addEventListener('click', async (event) => {
    event.preventDefault();
    const response = await fetch(ApiAuthBaseUrl +'user/login', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ email: username.value, password: password.value })
    })
    if (response.status === 200) {
        const data = await response.json();
        localStorage.setItem('accessToken', data.accessToken)
        localStorage.setItem('refreshToken', data.refreshToken)
        localStorage.setItem('email', username.value)
        window.location.href = '/Home/Managers'
    }
    else if (response.status === 400) {
        alert("Неправильный логин или пароль")
    }
});