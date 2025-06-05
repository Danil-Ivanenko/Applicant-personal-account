const accessToken = localStorage.getItem("accessToken")
const refreshToken = localStorage.getItem("refreshToken")

const levelsStatus = document.getElementById('levels-status');
const docsStatus = document.getElementById('docs-status');
const facultiesStatus = document.getElementById('faculties-status');
const programsStatus = document.getElementById('programs-status');

const importLevelsBtn = document.getElementById('import-levels-button'); 
const importDocsBtn = document.getElementById('import-docs-button');
const importFacultiesBtn = document.getElementById('import-faculties-button');
const importProgramsBtn = document.getElementById('import-programs-button');

const FACULTY = "FACULTY"
const EDLEVEL = "EDLEVEL"
const DOCTYPE = "DOCTYPE"
const PROGRAM = "PROGRAM"
getStatuses()
if (accessToken == null) {
    alert("Войдите в систему")
    window.location.href = '/Home'
}
importFacultiesBtn.addEventListener('click', async () => {
    await importDictionary(FACULTY)
});

importLevelsBtn.addEventListener('click', async () => {
    await importDictionary(EDLEVEL)
});

importDocsBtn.addEventListener('click', async () => {
    await importDictionary(DOCTYPE)
});

importProgramsBtn.addEventListener('click', async () => {
    await importDictionary(PROGRAM)
});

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
    if (response.status === 401) {
        alert("Войдите в систему")
        window.location.href = '/Home'
    }
}

async function getStatuses() {
    const response = await fetch(ApiImportBaseUrl + `General/get-import-statuses`, {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${accessToken}`
        }
    })
    if (response.status === 200) {
        const data = await response.json();
        levelsStatus.textContent = `Статус: ${data.edLevelStatus}`
        docsStatus.textContent = `Статус: ${data.docTypesStatus}`
        facultiesStatus.textContent = `Статус: ${data.facultiesStatus}`
        programsStatus.textContent = `Статус: ${data.programsStatus}`
    }
    if (response.status === 401) {
        await refreshTokenRequest();
    }
}

async function importDictionary(type) {
    let url = ApiImportBaseUrl + "General/";
    if (type == FACULTY) { url = url + "add-faculties"; facultiesStatus.textContent = `Статус: Started` }
    else if (type == EDLEVEL) { url = url + "add-education-levels"; levelsStatus.textContent = `Статус: Started` }
    else if (type == DOCTYPE) { url = url + "add-doc-types"; docsStatus.textContent = `Статус: Started` }
    else if (type == PROGRAM) { url = url + "add-programs"; programsStatus.textContent = `Статус: Started` }


    const response = await fetch(url, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${accessToken}`
        }
    })
    
    if (response.status === 200) {
        await getStatuses()
    }
    if (response.status === 401) {
        await refreshTokenRequest();
    }
    else {
        const data = await response.json();
        alert(data.detail);
        await getStatuses()
    }
}