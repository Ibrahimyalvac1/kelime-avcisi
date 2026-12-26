import { GAME_CONFIG } from "./config.js";
import { api, clearStoredAuth, getStoredToken, getStoredUser, setStoredAuth } from "./api.js";

const TURKISH_KEYBOARD_ROWS = [
  ["E", "R", "T", "Y", "U", "I", "O", "P", "Ğ", "Ü"],
  ["A", "S", "D", "F", "G", "H", "J", "K", "L", "Ş", "İ"],
  ["ENTER", "Z", "C", "V", "B", "N", "M", "Ö", "Ç", "SİL"]
];

const VALID_LETTERS = new Set("ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ".split(""));
const KEY_PRIORITY = { B: 1, Y: 2, G: 3 };
const DIFFICULTY_LABELS = { 1: "Kolay", 2: "Orta", 3: "Zor" };

const state = {
  user: getStoredUser(),
  profile: null,
  sessionId: null,
  status: 0, // 0: InProgress, 1: Won, 2: Lost
  guesses: [], // [{ guessText, resultCode }]
  currentGuess: "",
  keyStates: {}, // { 'A': 'G' | 'Y' | 'B' }
  isSubmitting: false
};

const el = {
  board: document.getElementById("game-board"),
  keyboard: document.getElementById("virtual-keyboard"),
  toastContainer: document.getElementById("toast-container"),
  statusBadge: document.getElementById("session-status-badge"),
  difficultySelect: document.getElementById("difficulty-select"),
  btnNewGame: document.getElementById("btn-new-game"),
  btnAuth: document.getElementById("btn-auth"),
  btnLogout: document.getElementById("btn-logout"),
  btnStats: document.getElementById("btn-stats"),
  btnAdmin: document.getElementById("btn-admin"),
  userMenu: document.getElementById("user-menu"),
  userBadge: document.getElementById("user-badge"),
  authModal: document.getElementById("auth-modal"),
  tabLogin: document.getElementById("tab-login"),
  tabRegister: document.getElementById("tab-register"),
  loginForm: document.getElementById("login-form"),
  registerForm: document.getElementById("register-form"),
  loginError: document.getElementById("login-error"),
  registerError: document.getElementById("register-error"),
  gameoverModal: document.getElementById("gameover-modal"),
  gameoverTitle: document.getElementById("gameover-title"),
  gameoverMessage: document.getElementById("gameover-message"),
  gameoverWord: document.getElementById("gameover-word"),
  gameoverScore: document.getElementById("gameover-score"),
  btnPlayAgain: document.getElementById("btn-play-again"),
  statsModal: document.getElementById("stats-modal"),
  statPlayed: document.getElementById("stat-played"),
  statWon: document.getElementById("stat-won"),
  statRate: document.getElementById("stat-rate"),
  statScore: document.getElementById("stat-score"),
  adminModal: document.getElementById("admin-modal"),
  addWordForm: document.getElementById("add-word-form"),
  newWordText: document.getElementById("new-word-text"),
  newWordDifficulty: document.getElementById("new-word-difficulty"),
  adminError: document.getElementById("admin-error"),
  wordList: document.getElementById("word-list")
};

function toTurkishUpper(value) {
  return value.toLocaleUpperCase("tr-TR");
}

function showToast(message) {
  const toast = document.createElement("div");
  toast.className = "toast";
  toast.textContent = message;
  el.toastContainer.appendChild(toast);
  setTimeout(() => toast.remove(), 2600);
}

function openModal(modal) {
  modal.classList.remove("hidden");
}

function closeModal(modal) {
  modal.classList.add("hidden");
}

function isAnyModalOpen() {
  return (
    !el.authModal.classList.contains("hidden") ||
    !el.gameoverModal.classList.contains("hidden") ||
    !el.statsModal.classList.contains("hidden") ||
    !el.adminModal.classList.contains("hidden")
  );
}

function renderAuthUI() {
  const isLoggedIn = Boolean(getStoredToken() && state.user);
  el.btnAuth.classList.toggle("hidden", isLoggedIn);
  el.userMenu.classList.toggle("hidden", !isLoggedIn);

  if (isLoggedIn) {
    el.userBadge.textContent = state.user.displayName || state.user.userName;
    const isAdmin = Array.isArray(state.user.roles) && state.user.roles.includes("Admin");
    el.btnAdmin.classList.toggle("hidden", !isAdmin);
  } else {
    el.btnAdmin.classList.add("hidden");
  }
}

function renderBoard() {
  el.board.innerHTML = "";
  for (let rowIdx = 0; rowIdx < GAME_CONFIG.maxAttempts; rowIdx++) {
    const rowEl = document.createElement("div");
    rowEl.className = "board-row";
    rowEl.setAttribute("role", "row");

    const submitted = state.guesses[rowIdx];
    const isCurrentRow = rowIdx === state.guesses.length && state.sessionId && state.status === 0;

    for (let colIdx = 0; colIdx < GAME_CONFIG.wordLength; colIdx++) {
      const tile = document.createElement("div");
      tile.className = "tile";
      tile.setAttribute("role", "gridcell");

      if (submitted) {
        const ch = submitted.guessText[colIdx] || "";
        const code = submitted.resultCode[colIdx] || "B";
        tile.textContent = ch;
        tile.classList.add(`state-${code}`);
        const labelMap = { G: "Doğru yer", Y: "Yanlış yer", B: "Yok" };
        tile.setAttribute("aria-label", `${ch}: ${labelMap[code] || ""}`);
      } else if (isCurrentRow) {
        const ch = state.currentGuess[colIdx] || "";
        tile.textContent = ch;
        if (ch) tile.classList.add("filled");
      }

      rowEl.appendChild(tile);
    }

    el.board.appendChild(rowEl);
  }
}

function renderKeyboard() {
  el.keyboard.innerHTML = "";
  for (const row of TURKISH_KEYBOARD_ROWS) {
    const rowEl = document.createElement("div");
    rowEl.className = "keyboard-row";

    for (const key of row) {
      const btn = document.createElement("button");
      btn.type = "button";
      btn.className = "key-btn";
      btn.textContent = key;
      btn.dataset.key = key;

      if (key === "ENTER" || key === "SİL") {
        btn.classList.add("key-wide");
      } else if (state.keyStates[key]) {
        btn.classList.add(`state-${state.keyStates[key]}`);
      }

      btn.addEventListener("click", () => handleKeyInput(key));
      rowEl.appendChild(btn);
    }

    el.keyboard.appendChild(rowEl);
  }
}

function updateKeyStatesFromGuess(guessText, resultCode) {
  for (let i = 0; i < GAME_CONFIG.wordLength; i++) {
    const ch = guessText[i];
    const nextState = resultCode[i];
    const prevState = state.keyStates[ch];
    if (!prevState || KEY_PRIORITY[nextState] > KEY_PRIORITY[prevState]) {
      state.keyStates[ch] = nextState;
    }
  }
}

function shakeCurrentRow() {
  const rows = el.board.querySelectorAll(".board-row");
  const targetRow = rows[state.guesses.length];
  if (!targetRow) return;
  targetRow.classList.remove("shake");
  void targetRow.offsetWidth;
  targetRow.classList.add("shake");
}

function updateStatusBadge() {
  if (!state.sessionId) {
    el.statusBadge.textContent = "Oturum bekleniyor";
    return;
  }
  if (state.status === 1) {
    el.statusBadge.textContent = "Kazanıldı!";
  } else if (state.status === 2) {
    el.statusBadge.textContent = "Kaybedildi";
  } else {
    const remaining = GAME_CONFIG.maxAttempts - state.guesses.length;
    el.statusBadge.textContent = `Kalan hak: ${remaining}`;
  }
}

async function startNewGame() {
  if (!getStoredToken()) {
    showToast("Oyun başlatmak için giriş yapmalısınız.");
    openModal(el.authModal);
    return;
  }

  try {
    const difficulty = el.difficultySelect.value || null;
    const session = await api.startGame(difficulty);
    state.sessionId = session.sessionId;
    state.status = session.status;
    state.guesses = [];
    state.currentGuess = "";
    state.keyStates = {};
    renderBoard();
    renderKeyboard();
    updateStatusBadge();
    showToast("Yeni oyun başladı! İyi şanslar.");
  } catch (err) {
    showToast(err.message);
    if (err.status === 401) {
      renderAuthUI();
      openModal(el.authModal);
    }
  }
}

async function submitCurrentGuess() {
  if (!state.sessionId || state.status !== 0) {
    showToast("Önce 'Yeni Oyun' başlatın.");
    return;
  }

  if (state.currentGuess.length !== GAME_CONFIG.wordLength) {
    shakeCurrentRow();
    showToast("Tahmin 5 harfli olmalıdır.");
    return;
  }

  if (state.isSubmitting) return;
  state.isSubmitting = true;

  try {
    const result = await api.submitGuess(state.sessionId, state.currentGuess);
    state.guesses.push(result.guess);
    state.currentGuess = "";
    state.status = result.status;
    updateKeyStatesFromGuess(result.guess.guessText, result.guess.resultCode);
    renderBoard();
    renderKeyboard();
    updateStatusBadge();

    if (result.status === 1 || result.status === 2) {
      await refreshProfile();
      el.gameoverTitle.textContent = result.status === 1 ? "Tebrikler, Kazandınız!" : "Oyun Bitti";
      el.gameoverMessage.textContent =
        result.status === 1
          ? `${state.guesses.length}. denemede doğru kelimeyi buldunuz.`
          : "Tahmin hakkınız doldu. Bir sonraki oyunda bol şans!";
      el.gameoverWord.textContent = result.targetWord || "-";
      el.gameoverScore.textContent = String(result.score);
      setTimeout(() => openModal(el.gameoverModal), 450);
    }
  } catch (err) {
    shakeCurrentRow();
    showToast(err.message);
    if (err.status === 401) {
      renderAuthUI();
      openModal(el.authModal);
    }
  } finally {
    state.isSubmitting = false;
  }
}

function handleKeyInput(key) {
  if (state.status !== 0 || !state.sessionId || state.isSubmitting) {
    if (!state.sessionId && key === "ENTER") {
      startNewGame();
    }
    return;
  }

  if (key === "ENTER") {
    submitCurrentGuess();
    return;
  }

  if (key === "SİL" || key === "BACKSPACE") {
    if (state.currentGuess.length > 0) {
      state.currentGuess = state.currentGuess.slice(0, -1);
      renderBoard();
    }
    return;
  }

  const upper = toTurkishUpper(key);
  if (upper.length === 1 && VALID_LETTERS.has(upper) && state.currentGuess.length < GAME_CONFIG.wordLength) {
    state.currentGuess += upper;
    renderBoard();
  }
}

async function refreshProfile() {
  if (!getStoredToken()) {
    state.profile = null;
    return;
  }
  try {
    state.profile = await api.getProfile();
  } catch {
    state.profile = null;
  }
}

async function openStatsModal() {
  if (!getStoredToken()) {
    showToast("İstatistikleri görmek için giriş yapmalısınız.");
    openModal(el.authModal);
    return;
  }
  await refreshProfile();
  const p = state.profile || { gamesPlayed: 0, gamesWon: 0, totalScore: 0 };
  const rate = p.gamesPlayed > 0 ? Math.round((p.gamesWon / p.gamesPlayed) * 100) : 0;
  el.statPlayed.textContent = String(p.gamesPlayed);
  el.statWon.textContent = String(p.gamesWon);
  el.statRate.textContent = `%${rate}`;
  el.statScore.textContent = String(p.totalScore);
  openModal(el.statsModal);
}

async function loadAdminWords() {
  el.adminError.classList.add("hidden");
  el.wordList.innerHTML = "<p class='user-badge'>Yükleniyor...</p>";
  try {
    const words = await api.getWords();
    el.wordList.innerHTML = "";
    if (words.length === 0) {
      el.wordList.innerHTML = "<p class='user-badge'>Kayıtlı kelime bulunamadı.</p>";
      return;
    }

    for (const word of words) {
      const item = document.createElement("div");
      item.className = "word-item";

      const info = document.createElement("div");
      info.className = "word-item-info";
      info.innerHTML = `<strong>${word.text}</strong><span class="word-item-diff">${DIFFICULTY_LABELS[word.difficulty] || "Orta"}</span>`;

      const delBtn = document.createElement("button");
      delBtn.type = "button";
      delBtn.className = "btn btn-danger btn-sm";
      delBtn.textContent = "Sil";
      delBtn.addEventListener("click", async () => {
        el.adminError.classList.add("hidden");
        try {
          await api.deleteWord(word.id);
          showToast(`'${word.text}' silindi.`);
          await loadAdminWords();
        } catch (err) {
          el.adminError.textContent = err.message;
          el.adminError.classList.remove("hidden");
        }
      });

      item.appendChild(info);
      item.appendChild(delBtn);
      el.wordList.appendChild(item);
    }
  } catch (err) {
    el.wordList.innerHTML = "";
    el.adminError.textContent = err.message;
    el.adminError.classList.remove("hidden");
  }
}

function bindEvents() {
  document.querySelectorAll("[data-close-modal]").forEach((btn) => {
    btn.addEventListener("click", () => {
      const targetId = btn.getAttribute("data-close-modal");
      closeModal(document.getElementById(targetId));
    });
  });

  el.btnAuth.addEventListener("click", () => openModal(el.authModal));
  el.btnNewGame.addEventListener("click", startNewGame);
  el.btnStats.addEventListener("click", openStatsModal);
  el.btnPlayAgain.addEventListener("click", () => {
    closeModal(el.gameoverModal);
    startNewGame();
  });

  el.btnLogout.addEventListener("click", () => {
    clearStoredAuth();
    state.user = null;
    state.profile = null;
    state.sessionId = null;
    state.guesses = [];
    state.currentGuess = "";
    state.keyStates = {};
    state.status = 0;
    renderAuthUI();
    renderBoard();
    renderKeyboard();
    updateStatusBadge();
    showToast("Çıkış yapıldı.");
  });

  el.tabLogin.addEventListener("click", () => {
    el.tabLogin.classList.add("active");
    el.tabRegister.classList.remove("active");
    el.loginForm.classList.remove("hidden");
    el.registerForm.classList.add("hidden");
  });

  el.tabRegister.addEventListener("click", () => {
    el.tabRegister.classList.add("active");
    el.tabLogin.classList.remove("active");
    el.registerForm.classList.remove("hidden");
    el.loginForm.classList.add("hidden");
  });

  el.loginForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    el.loginError.classList.add("hidden");
    const identifier = document.getElementById("login-identifier").value.trim();
    const password = document.getElementById("login-password").value;

    try {
      const auth = await api.login(identifier, password);
      setStoredAuth(auth);
      state.user = getStoredUser();
      renderAuthUI();
      closeModal(el.authModal);
      showToast(`Hoş geldin, ${state.user.displayName || state.user.userName}!`);
      await startNewGame();
    } catch (err) {
      el.loginError.textContent = err.message;
      el.loginError.classList.remove("hidden");
    }
  });

  el.registerForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    el.registerError.classList.add("hidden");
    const userName = document.getElementById("reg-username").value.trim();
    const displayName = document.getElementById("reg-displayname").value.trim();
    const email = document.getElementById("reg-email").value.trim();
    const password = document.getElementById("reg-password").value;

    try {
      const auth = await api.register(userName, displayName, email, password);
      setStoredAuth(auth);
      state.user = getStoredUser();
      renderAuthUI();
      closeModal(el.authModal);
      showToast(`Kayıt başarılı! Hoş geldin, ${state.user.displayName || state.user.userName}!`);
      await startNewGame();
    } catch (err) {
      el.registerError.textContent = err.message;
      el.registerError.classList.remove("hidden");
    }
  });

  el.btnAdmin.addEventListener("click", async () => {
    openModal(el.adminModal);
    await loadAdminWords();
  });

  el.addWordForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    el.adminError.classList.add("hidden");
    const text = toTurkishUpper(el.newWordText.value.trim());
    const difficulty = el.newWordDifficulty.value;

    try {
      await api.createWord(text, difficulty);
      el.newWordText.value = "";
      showToast(`'${text}' kelimesi eklendi.`);
      await loadAdminWords();
    } catch (err) {
      el.adminError.textContent = err.message;
      el.adminError.classList.remove("hidden");
    }
  });

  document.addEventListener("keydown", (e) => {
    if (isAnyModalOpen()) return;
    const tag = e.target?.tagName;
    if (tag === "INPUT" || tag === "TEXTAREA" || tag === "SELECT") return;
    if (e.ctrlKey || e.metaKey || e.altKey) return;

    if (e.key === "Enter") {
      e.preventDefault();
      handleKeyInput("ENTER");
    } else if (e.key === "Backspace") {
      e.preventDefault();
      handleKeyInput("SİL");
    } else if (e.key.length === 1) {
      handleKeyInput(e.key);
    }
  });
}

function init() {
  renderAuthUI();
  renderBoard();
  renderKeyboard();
  updateStatusBadge();
  bindEvents();

  if (getStoredToken()) {
    refreshProfile();
  }
}

init();
