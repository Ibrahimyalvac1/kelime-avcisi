import { API_BASE_URL, GAME_CONFIG } from "./config.js";

export function getStoredToken() {
  return localStorage.getItem(GAME_CONFIG.storageTokenKey);
}

export function setStoredAuth(authResponse) {
  localStorage.setItem(GAME_CONFIG.storageTokenKey, authResponse.token);
  localStorage.setItem(
    GAME_CONFIG.storageUserKey,
    JSON.stringify({
      userId: authResponse.userId,
      userName: authResponse.userName,
      displayName: authResponse.displayName,
      roles: authResponse.roles || []
    })
  );
}

export function getStoredUser() {
  const raw = localStorage.getItem(GAME_CONFIG.storageUserKey);
  if (!raw) return null;
  try {
    return JSON.parse(raw);
  } catch {
    return null;
  }
}

export function clearStoredAuth() {
  localStorage.removeItem(GAME_CONFIG.storageTokenKey);
  localStorage.removeItem(GAME_CONFIG.storageUserKey);
}

async function request(path, options = {}) {
  const token = getStoredToken();
  const headers = {
    "Content-Type": "application/json",
    ...(options.headers || {})
  };

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  let response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      ...options,
      headers
    });
  } catch {
    throw new Error("Sunucuya bağlanılamadı. API'nin çalıştığından emin olun.");
  }

  if (response.status === 204) {
    return null;
  }

  const contentType = response.headers.get("content-type") || "";
  const isJson = contentType.includes("application/json") || contentType.includes("application/problem+json");
  const payload = isJson ? await response.json() : null;

  if (!response.ok) {
    if (response.status === 401 && path !== "/api/auth/login") {
      clearStoredAuth();
    }

    let message = payload?.detail || payload?.title || `İstek başarısız (${response.status}).`;
    if (payload?.errors) {
      const firstKey = Object.keys(payload.errors)[0];
      if (firstKey && Array.isArray(payload.errors[firstKey]) && payload.errors[firstKey].length > 0) {
        message = payload.errors[firstKey][0];
      }
    }
    const err = new Error(message);
    err.status = response.status;
    throw err;
  }

  return payload;
}

export const api = {
  login: (emailOrUserName, password) =>
    request("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({ emailOrUserName, password })
    }),

  register: (userName, displayName, email, password) =>
    request("/api/auth/register", {
      method: "POST",
      body: JSON.stringify({ userName, displayName, email, password })
    }),

  getProfile: () => request("/api/auth/me"),

  startGame: (difficulty = null) =>
    request("/api/game/start", {
      method: "POST",
      body: JSON.stringify(difficulty ? { difficulty: Number(difficulty) } : {})
    }),

  getSession: (sessionId) => request(`/api/game/${sessionId}`),

  submitGuess: (sessionId, guessText) =>
    request(`/api/game/${sessionId}/guess`, {
      method: "POST",
      body: JSON.stringify({ guessText })
    }),

  getWords: () => request("/api/words"),

  createWord: (text, difficulty) =>
    request("/api/words", {
      method: "POST",
      body: JSON.stringify({ text, difficulty: Number(difficulty) })
    }),

  deleteWord: (id) =>
    request(`/api/words/${id}`, {
      method: "DELETE"
    })
};
