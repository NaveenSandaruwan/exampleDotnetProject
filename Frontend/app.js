const storageKeys = {
  apiBaseUrl: "apiBaseUrl",
  token: "apiToken",
};

function getConfig() {
  const storedApiBaseUrl = localStorage.getItem(storageKeys.apiBaseUrl) || "";
  const apiBaseUrl = storedApiBaseUrl || "https://localhost:5062";

  return {
    apiBaseUrl: apiBaseUrl.startsWith("http://localhost:5062")
      ? apiBaseUrl.replace("http://localhost:5062", "https://localhost:5062")
      : apiBaseUrl,
    token: localStorage.getItem(storageKeys.token) || "",
  };
}

function setConfig(apiBaseUrl, token) {
  localStorage.setItem(storageKeys.apiBaseUrl, apiBaseUrl);
  localStorage.setItem(storageKeys.token, token);
}

function clearConfig() {
  localStorage.removeItem(storageKeys.apiBaseUrl);
  localStorage.removeItem(storageKeys.token);
}

async function login(apiBaseUrl, username, password) {
  const response = await fetch(`${apiBaseUrl}/api/login`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify({ username, password }),
  });

  const body = await response.json();
  if (!response.ok) {
    throw new Error(body.message || "Invalid credentials");
  }

  return body.token;
}

async function callProtected(apiBaseUrl, token, path) {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    method: "GET",
    headers: {
      Accept: "application/json",
      Authorization: `Bearer ${token}`,
    },
  });

  const bodyText = await response.text();
  let body;

  try {
    body = JSON.parse(bodyText);
  } catch {
    body = bodyText;
  }

  if (!response.ok) {
    throw new Error(typeof body === "string" ? body : JSON.stringify(body));
  }

  return body;
}

function initLoginPage() {
  const form = document.getElementById("loginForm");
  if (!form) {
    return;
  }

  const apiBaseUrlInput = document.getElementById("apiBaseUrl");
  const usernameInput = document.getElementById("username");
  const passwordInput = document.getElementById("password");
  const status = document.getElementById("status");

  const cfg = getConfig();
  apiBaseUrlInput.value = cfg.apiBaseUrl;

  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    status.classList.remove("error");
    status.textContent = "Signing in...";

    const apiBaseUrl = apiBaseUrlInput.value.trim();
    const username = usernameInput.value.trim();
    const password = passwordInput.value.trim();

    try {
      const token = await login(apiBaseUrl, username, password);
      setConfig(apiBaseUrl, token);
      status.textContent = "Login successful. Redirecting...";
      window.location.href = "home.html";
    } catch (error) {
      status.classList.add("error");
      status.textContent = `Login failed: ${error.message}`;
    }
  });
}

function initHomePage() {
  const output = document.getElementById("output");
  if (!output) {
    return;
  }

  const { apiBaseUrl, token } = getConfig();
  if (!token) {
    window.location.href = "login.html";
    return;
  }

  const loadStudentsBtn = document.getElementById("loadStudentsBtn");
  const loadTeachersBtn = document.getElementById("loadTeachersBtn");
  const logoutBtn = document.getElementById("logoutBtn");

  async function load(path, label) {
    output.textContent = `Loading ${label}...`;

    try {
      const data = await callProtected(apiBaseUrl, token, path);
      output.textContent = JSON.stringify(data, null, 2);
    } catch (error) {
      output.textContent = `Request failed: ${error.message}`;
    }
  }

  loadStudentsBtn.addEventListener("click", () =>
    load("/api/student", "students"),
  );
  loadTeachersBtn.addEventListener("click", () =>
    load("/api/teacher", "teachers"),
  );

  logoutBtn.addEventListener("click", () => {
    clearConfig();
    window.location.href = "login.html";
  });
}

initLoginPage();
initHomePage();
