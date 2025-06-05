const accessToken = localStorage.getItem("accessToken")
const refreshToken = localStorage.getItem("refreshToken")
const facultiesSelecet = document.getElementById("newManagerFaculetInput")
const saveNewManagerButton = document.getElementById("saveNewManagerButton")
let faculties = [];
initializeData();
async function initializeData() {
    await getFaculties()
    for (const faculty of faculties) {
        const option = document.createElement('option');
        option.value = faculty.id;           
        option.textContent = faculty.name;   
        facultiesSelecet.appendChild(option);
    }
    await getManagers()
}


if (accessToken == null) {
    alert("Войдите в систему")
    window.location.href = '/Home'
}

saveNewManagerButton.addEventListener('click', async () => {

    const newManagerName = document.getElementById("newManagerNameInput");
    const newManagerEmail = document.getElementById("newManagerEmailInput");
    const newManagerIsMain = document.getElementById("newManagerIsMainInput");
    const newManagerFaculetInput = document.getElementById("newManagerFaculetInput");
    const newManagerPassword = document.getElementById("newManagerPassword");
    console.log(newManagerFaculetInput.value)
    const response = await fetch(ApiAuthBaseUrl + 'user/admin-create-manager', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${accessToken}` 
        },
        body: JSON.stringify({
            name: newManagerName.value,
            email: newManagerEmail.value,
            password: newManagerPassword.value,
            isMain: newManagerIsMain.value == "true" ? true : false,
            facultyId: newManagerFaculetInput.value == 'null' ? null : newManagerPassword.value

        })
    })
    if (response.status === 200) {
        location.reload()
    }
    else if (response.status === 401) {
        await refreshTokenRequest()
    }
    else {
        const data = await response.json();
        console.log(data)
        alert(data.detail)
    }
});

async function getManagers() {
    try
    {
        const response = await fetch(ApiAuthBaseUrl + `user/get-managers`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${accessToken}` 
            },
        })

        if (response.status === 200) {

            const data = await response.json();

            var content_up = document.querySelector(".content-up")
            var template = document.querySelector("template")

            for (let i = 0; i < data.length; i++)
            {
                const manager = data[i];
                const clone = template.content.cloneNode(true);
                
                const managerForm = clone.querySelector(".Managers")
                managerForm.dataset.id = manager.id

                const managerName = clone.querySelector('.managerName');
                managerName.textContent = manager.name;

                const managerEmail = clone.querySelector(".managerEmail");
                managerEmail.textContent = manager.email;
                
                const managerIsMain = clone.querySelector('.managerIsMain');
                managerIsMain.textContent = manager.isMain == true ? "true" : "false" 

                const managerFacultyId = clone.querySelector('.managerFacultyId');

                if (faculties.find(faculty => faculty.id == manager.facultyId) != null)
                { managerFacultyId.textContent = faculties.find(faculty => faculty.id == manager.facultyId).name; }
                
                

                const editButton = clone.querySelector('.editButton')
                const saveButton = clone.querySelector('.saveButton')
                const deleteButton = clone.querySelector('.deleteButton')
                const newPasswordCol = clone.querySelector('.col-new-password')

                const newPasswordInput = clone.querySelector('.newManagerPassword')
                const nameInput = clone.querySelector('.managerNameInput');
                const emailInput = clone.querySelector('.managerEmailInput');
                const isMainInput = clone.querySelector('.managerIsMainInput');

                deleteButton.addEventListener('click', async () => {
                    await deleteManager(manager.id)
                });

                editButton.addEventListener('click', function () {
                    


                    nameInput.style.display = 'inline';
                    
                    nameInput.value = managerName.textContent;
                    emailInput.value = managerEmail.textContent;
                    isMainInput.value = managerIsMain.textContent === 'true' ? 'true' : 'false';


                    
                    managerName.style.display = 'none';

                    newPasswordCol.style.display = '';

                    managerEmail.style.display = 'none';
                    emailInput.style.display = '';

                    managerIsMain.style.display = 'none';
                    isMainInput.style.display = '';

                    editButton.style.display = "none";
                    saveButton.style.display = "";

                }); 
                saveButton.addEventListener('click', async () => {



                    const response = await fetch(ApiAuthBaseUrl + `user/admin-change-manager/${manager.id}`, {
                        method: 'PUT',
                        headers: {
                            'Content-Type': 'application/json',
                            'Authorization': `Bearer ${accessToken}` 
                        },
                        body: JSON.stringify({
                            name: nameInput.value,
                            email: emailInput.value,
                            password: newPasswordInput.value == '' ? null : newPasswordInput.value,
                            isMain: isMainInput.value == "true" ? true : false
                        })
                    })
                    if (response.status === 200) {
                        location.reload()
                    }
                    else if (response.status === 400) {
                        const data = await response.json();
                        let errorMessage = ""
                        if ('detail' in data) {
                            errorMessage += data.detail
                        }
                        if ('errors' in data) {
                            for (const field in data.errors) {
                                const errors = data.errors[field];
                                if (Array.isArray(errors)) {
                                    errors.forEach(error => errorMessage += `${field} :  ${error}\n`);
                                }
                                else {
                                    errorMessage += `${field}  + ${errors}\n`;
                                }
                            }
                        }
                        alert(errorMessage)
                    }
                    else if (response.status === 401) {
                        await refreshTokenRequest()
                    }

                })


                content_up.appendChild(clone)

            }

           
        }
        else if (response.status === 401) {
            await refreshTokenRequest()
        }

    }
    catch (err)
    {
        console.log(err);
    }

}

async function deleteManager(id) {

    try {
        const response = await fetch(ApiAuthBaseUrl + `user/admin-delete-manager/${id}`, {
            method: 'DELETE',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${accessToken}`
            },
        })

        if (response.status === 200) {
            location.reload()
        }
        else if (response.status === 401)
        {
            await refreshTokenRequest()
        }
    }
    catch
    {
        alert("Failed to delete")
    }
}


async function refreshTokenRequest() {

    const response = await fetch(ApiAuthBaseUrl + `user/refresh-token`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${accessToken}`
        },
        body: JSON.stringify({ refreshToken: refreshToken })

    })
    if (response.status === 200) {
        const data = await response.json();
        localStorage.setItem('accessToken', data.accessToken)
        localStorage.setItem('refreshToken', data.refreshToken)
    }
    else
    {
        alert("Войдите в систему")
        window.location.href = '/Home'
    }
}

async function getFaculties() {

    const response = await fetch(ApiImportBaseUrl + `General/get-faculties`, {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${accessToken}`
        },
    })
    if (response.status === 200) {
        const data = await response.json();
        faculties = data;
    }
    else {
        alert("Войдите в систему")
        window.location.href = '/Home'
    }
}

