(function () {
  "use strict";

  var THEME_BG = {
    lavender: "#f6f4ff",
    frost: "#f8fafc",
    midnight: "#151622",
    mint: "#effaf6",
    paper: "#faf5eb"
  };

  var THEME_ACCENT = {
    lavender: "#6c5ce7",
    frost: "#2563eb",
    midnight: "#9588ff",
    mint: "#108e6e",
    paper: "#a85f2a"
  };

  var DEFAULT_CONFIG = {
    theme: "lavender",
    inputStyle: "pill",
    fontFamily: "default",
    artFontTitleOnly: false,
    fontSize: "md",
    width: 380,
    maxHeight: 220,
    opacity: 1.0,
    selectionTranslate: true,
    selectionMode: "direct",
    selectionLang: "both",
    selectionFollow: true,
    autoCollapseOnBlur: false,
    autoTopOnHold: true,
    ignoredApps: "",
    startupPosMode: "topRight",
    hotkey: "Alt+Q",
    closeToTray: true,
    autoStart: false,
    saveHistory: true,
    autoSearch: true,
    alwaysOnTop: false
  };

  var state = {
    config: Object.assign({}, DEFAULT_CONFIG),
    history: [],
    reqSeq: 0,
    suggestSeq: 0,
    activeQuery: "",
    activeTab: "",
    lastResult: null,
    settingsOpen: false,
    settingsTab: "appearance",
    suggestItems: [],
    suggestIndex: -1,
    hostReady: false
  };

  var appEl = document.getElementById("app");
  var topBar = document.getElementById("topBar");
  var searchInput = document.getElementById("searchInput");
  var detectPill = document.getElementById("detectPill");
  var langBadge = document.getElementById("langBadge");
  var clearBtn = document.getElementById("clearBtn");
  var goBtn = document.getElementById("goBtn");
  var snapTopRightBtn = document.getElementById("snapTopRightBtn");
  var settingsBtn = document.getElementById("settingsBtn");
  var minBtn = document.getElementById("minBtn");
  var closeBtn = document.getElementById("closeBtn");
  var settingsPanel = document.getElementById("settingsPanel");
  var closeSettingsBtn = document.getElementById("closeSettingsBtn");
  var settingsTabs = document.getElementById("settingsTabs");
  var paneAppearance = document.getElementById("paneAppearance");
  var paneBehavior = document.getElementById("paneBehavior");
  var paneHistory = document.getElementById("paneHistory");
  var clearHistoryBtn = document.getElementById("clearHistoryBtn");
  var historyList = document.getElementById("historyList");
  var suggestPanel = document.getElementById("suggestPanel");
  var resultPanel = document.getElementById("resultPanel");
  var opacitySlider = document.getElementById("opacitySlider");
  var opacityValue = document.getElementById("opacityValue");
  var artFontTitleOnlyToggle = document.getElementById("artFontTitleOnlyToggle");
  var selectTranslateToggle = document.getElementById("selectTranslateToggle");
  var selectFollowToggle = document.getElementById("selectFollowToggle");
  var selectionLangDesc = document.getElementById("selectionLangDesc");
  var autoCollapseToggle = document.getElementById("autoCollapseToggle");
  var autoTopOnHoldToggle = document.getElementById("autoTopOnHoldToggle");
  var ignoredAppsInput = document.getElementById("ignoredAppsInput");
  var hotkeyStatusDesc = document.getElementById("hotkeyStatusDesc");
  var closeToTrayToggle = document.getElementById("closeToTrayToggle");
  var autoStartToggle = document.getElementById("autoStartToggle");
  var saveHistoryToggle = document.getElementById("saveHistoryToggle");
  var saveHistoryQuickToggle = document.getElementById("saveHistoryQuickToggle");
  var historyStatusLabel = document.getElementById("historyStatusLabel");
  var autoSearchToggle = document.getElementById("autoSearchToggle");
  var alwaysOnTopToggle = document.getElementById("alwaysOnTopToggle");
  var toastEl = document.getElementById("toast");

  var audioPlayer = new Audio();
  var searchTimer = null;
  var suggestTimer = null;
  var toastTimer = null;
  var resizeRaf = null;

  function postHost(msg) {
    if (window.chrome && window.chrome.webview) {
      window.chrome.webview.postMessage(msg);
    }
  }

  function asArr(v) {
    if (Array.isArray(v)) return v;
    return v !== null && v !== undefined ? [v] : [];
  }

  function esc(str) {
    if (str === null || str === undefined) return "";
    return String(str)
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;")
      .replace(/"/g, "&quot;")
      .replace(/'/g, "&#39;");
  }

  function escKeepBold(str) {
    return esc(str)
      .replace(/&lt;b&gt;/gi, "<b>")
      .replace(/&lt;\/b&gt;/gi, "</b>");
  }

  function extractInlineText(node) {
    if (node === null || node === undefined) return "";
    if (typeof node === "string" || typeof node === "number") return String(node);
    if (Array.isArray(node)) {
      return node.map(extractInlineText).join("");
    }
    if (typeof node === "object") {
      if (node["#text"] !== undefined) return String(node["#text"]);
      if (node.i !== undefined) return extractInlineText(node.i);
    }
    return "";
  }

  function containsChinese(text) {
    return /[\u4e00-\u9fff]/.test(text);
  }

  function showToast(msg) {
    toastEl.textContent = msg || "已完成";
    toastEl.classList.remove("hidden");
    clearTimeout(toastTimer);
    toastTimer = setTimeout(function () {
      toastEl.classList.add("hidden");
    }, 1500);
  }

  function copyToClipboard(text) {
    if (!text) return;
    postHost({ type: "copyText", text: text });
    if (navigator.clipboard && navigator.clipboard.writeText) {
      navigator.clipboard.writeText(text).catch(function () {});
    }
    showToast("已复制到剪贴板");
  }

  function speakText(text, voiceType) {
    if (!text) return;
    postHost({ type: "speak", text: text, voiceType: voiceType || 2 });
  }

  function syncWindowSize() {
    if (resizeRaf) cancelAnimationFrame(resizeRaf);
    resizeRaf = requestAnimationFrame(function () {
      var h = Math.ceil(appEl.getBoundingClientRect().height);
      postHost({
        type: "resize",
        width: state.config.width || 380,
        height: Math.max(66, h)
      });
    });
  }

  if (typeof ResizeObserver !== "undefined") {
    var ro = new ResizeObserver(function () {
      syncWindowSize();
    });
    ro.observe(appEl);
  }

  function applyConfig(save) {
    var cfg = state.config;
    document.body.setAttribute("data-theme", cfg.theme);
    document.body.setAttribute("data-input", cfg.inputStyle);
    document.body.setAttribute("data-size", cfg.fontSize);
    document.body.setAttribute("data-font", cfg.fontFamily || "default");
    document.body.setAttribute("data-body-standard", cfg.artFontTitleOnly ? "true" : "false");
    document.documentElement.style.setProperty("--result-max-h", (cfg.maxHeight || 220) + "px");

    if (state.hostReady) {
      postHost({
        type: "setBackColor",
        value: THEME_BG[cfg.theme] || THEME_BG.lavender,
        accent: THEME_ACCENT[cfg.theme] || THEME_ACCENT.lavender
      });
      postHost({ type: "setOpacity", value: cfg.opacity });
      postHost({ type: "setTopMost", value: !!cfg.alwaysOnTop });
      postHost({ type: "setSelectionTranslate", value: cfg.selectionTranslate !== false });
      postHost({ type: "setSelectionMode", value: cfg.selectionMode || "direct" });
      postHost({ type: "setSelectionLang", value: cfg.selectionLang || "both" });
      postHost({ type: "setSelectionFollow", value: cfg.selectionFollow !== false });
      postHost({ type: "setAutoCollapse", value: !!cfg.autoCollapseOnBlur });
      postHost({ type: "setAutoTopOnHold", value: cfg.autoTopOnHold !== false });
      postHost({ type: "setIgnoredApps", value: cfg.ignoredApps || "" });
      postHost({ type: "setStartupPosMode", value: cfg.startupPosMode || "topRight" });
      postHost({ type: "setCloseToTray", value: cfg.closeToTray !== false });
    }

    // Sync controls UI
    document.querySelectorAll("#themeGrid .theme-chip").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-theme") === cfg.theme);
    });
    document.querySelectorAll("#fontGrid .theme-chip").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-font") === (cfg.fontFamily || "default"));
    });
    document.querySelectorAll("#inputStyleGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-input") === cfg.inputStyle);
    });
    document.querySelectorAll("#sizeGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-size") === cfg.fontSize);
    });
    document.querySelectorAll("#widthGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", Number(el.getAttribute("data-width")) === Number(cfg.width));
    });
    document.querySelectorAll("#heightGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", Number(el.getAttribute("data-maxh")) === Number(cfg.maxHeight || 220));
    });
    document.querySelectorAll("#selectionModeGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-selmode") === (cfg.selectionMode || "direct"));
    });
    document.querySelectorAll("#selectionLangGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-sellang") === (cfg.selectionLang || "both"));
    });
    updateSelectionLangHint(cfg.selectionLang || "both");
    updateDetectBadge(searchInput.value.trim());
    document.querySelectorAll("#startupPosGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-posmode") === (cfg.startupPosMode || "topRight"));
    });
    document.querySelectorAll("#hotkeyGroup .seg-btn").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-hotkey") === (cfg.hotkey || "Alt+Q"));
    });

    var pct = Math.round(cfg.opacity * 100);
    opacitySlider.value = String(pct);
    opacityValue.textContent = pct + "%";
    var selOn = cfg.selectionTranslate !== false;
    var histOn = cfg.saveHistory !== false;
    var trayOn = cfg.closeToTray !== false;
    artFontTitleOnlyToggle.checked = !!cfg.artFontTitleOnly;
    selectTranslateToggle.checked = selOn;
    selectFollowToggle.checked = cfg.selectionFollow !== false;
    autoCollapseToggle.checked = !!cfg.autoCollapseOnBlur;
    autoTopOnHoldToggle.checked = cfg.autoTopOnHold !== false;
    if (document.activeElement !== ignoredAppsInput) {
      ignoredAppsInput.value = cfg.ignoredApps || "";
    }
    closeToTrayToggle.checked = trayOn;
    closeBtn.title = trayOn ? "隐藏到托盘" : "退出轻译";
    autoStartToggle.checked = !!cfg.autoStart;
    saveHistoryToggle.checked = histOn;
    saveHistoryQuickToggle.checked = histOn;
    historyStatusLabel.textContent = histOn ? "最近查询记录" : "最近查询记录（已暂停记录）";
    autoSearchToggle.checked = !!cfg.autoSearch;
    alwaysOnTopToggle.checked = !!cfg.alwaysOnTop;

    syncWindowSize();
    if (save) {
      postHost({ type: "saveConfig", data: cfg });
    }
  }

  function switchSettingsTab(tab) {
    state.settingsTab = tab || "appearance";
    settingsTabs.querySelectorAll("[data-stab]").forEach(function (el) {
      el.classList.toggle("active", el.getAttribute("data-stab") === state.settingsTab);
    });
    paneAppearance.classList.toggle("hidden", state.settingsTab !== "appearance");
    paneBehavior.classList.toggle("hidden", state.settingsTab !== "behavior");
    paneHistory.classList.toggle("hidden", state.settingsTab !== "history");
    if (state.settingsTab === "history") {
      renderHistory();
    }
    syncWindowSize();
  }

  function toggleSettingsPanel(force) {
    state.settingsOpen = force !== undefined ? force : !state.settingsOpen;
    settingsPanel.classList.toggle("hidden", !state.settingsOpen);
    settingsBtn.classList.toggle("active", state.settingsOpen);
    if (state.settingsOpen && state.settingsTab === "history") {
      renderHistory();
    }
    syncWindowSize();
  }

  function addHistory(query, summary) {
    if (!query || state.config.saveHistory === false) return;
    var list = state.history.filter(function (x) {
      return x.q.toLowerCase() !== query.toLowerCase();
    });
    list.unshift({ q: query, s: summary || "" });
    if (list.length > 30) list = list.slice(0, 30);
    state.history = list;
    postHost({ type: "saveHistory", data: list });
    if (state.settingsOpen && state.settingsTab === "history") renderHistory();
  }

  function renderHistory() {
    if (!state.history || state.history.length === 0) {
      historyList.innerHTML = '<div class="empty-state" style="width:100%;padding:10px;">暂无查询历史</div>';
      return;
    }
    historyList.innerHTML = state.history
      .map(function (item) {
        return (
          '<button class="history-item" data-q="' +
          esc(item.q) +
          '"><span>' +
          esc(item.q) +
          "</span>" +
          (item.s ? '<span class="history-sub">' + esc(item.s) + "</span>" : "") +
          "</button>"
        );
      })
      .join("");
  }

  function updateDetectBadge(val) {
    if (!val) {
      detectPill.textContent = "";
      detectPill.classList.add("hidden");
      var sLang = (state.config && state.config.selectionLang) || "both";
      if (sLang === "zh") langBadge.textContent = "划词·中→EN";
      else if (sLang === "en") langBadge.textContent = "划词·EN→中";
      else langBadge.textContent = "EN ⇄ 中";
      clearBtn.classList.add("hidden");
      return;
    }
    detectPill.classList.remove("hidden");
    clearBtn.classList.remove("hidden");
    if (containsChinese(val)) {
      detectPill.textContent = "中→英";
      langBadge.textContent = "中 → EN";
    } else {
      detectPill.textContent = "英→中";
      langBadge.textContent = "EN → 中";
    }
  }

  function hideSuggestions() {
    state.suggestItems = [];
    state.suggestIndex = -1;
    suggestPanel.classList.add("hidden");
    suggestPanel.innerHTML = "";
    syncWindowSize();
  }

  function renderSuggestions(items) {
    state.suggestItems = items || [];
    state.suggestIndex = -1;
    if (!items || items.length === 0 || !searchInput.value.trim()) {
      hideSuggestions();
      return;
    }
    suggestPanel.innerHTML = items
      .map(function (it, idx) {
        return (
          '<div class="suggest-item" data-idx="' +
          idx +
          '" data-q="' +
          esc(it.entry) +
          '"><span class="suggest-word">' +
          esc(it.entry) +
          '</span><span class="suggest-exp">' +
          esc(it.explain || "") +
          "</span></div>"
        );
      })
      .join("");
    suggestPanel.classList.remove("hidden");
    syncWindowSize();
  }

  function triggerLookup(query, keepSuggestions) {
    var q = (query !== undefined ? query : searchInput.value).trim();
    if (!q) {
      clearAll();
      return;
    }
    if (!keepSuggestions) hideSuggestions();
    toggleSettingsPanel(false);

    state.activeQuery = q;
    state.reqSeq += 1;
    var reqId = state.reqSeq;

    if (!state.lastResult || state.lastResult.query.toLowerCase() !== q.toLowerCase()) {
      state.activeTab = "";
      resultPanel.innerHTML = '<div class="loading-state">查询中...</div>';
      resultPanel.classList.remove("hidden");
      syncWindowSize();
    }

    postHost({ type: "lookup", query: q, reqId: reqId });
  }

  function clearAll() {
    searchInput.value = "";
    state.activeQuery = "";
    state.lastResult = null;
    updateDetectBadge("");
    hideSuggestions();
    resultPanel.classList.add("hidden");
    resultPanel.innerHTML = "";
    postHost({ type: "cleared" });
    searchInput.focus();
    syncWindowSize();
  }

  function splitPosAndSenses(rawLine) {
    var text = String(rawLine || "").trim();
    var m = text.match(/^([a-zA-Z&./]+\.)\s*(.+)$/);
    var pos = "";
    var body = text;
    if (m) {
      pos = m[1];
      body = m[2];
    }
    // Split on Chinese/English semicolons while keeping text crisp
    var senses = body
      .split(/[；;]+/)
      .map(function (s) { return s.trim(); })
      .filter(Boolean);
    return { pos: pos, senses: senses.length ? senses : [body] };
  }

  function extractEnglishData(payload) {
    var yd = payload.youdao || {};
    var ec = yd.ec || {};
    var ecWord = asArr(ec.word)[0] || {};
    var simpleWord = asArr((yd.simple || {}).word)[0] || {};
    var expandList = asArr((yd.expand_ec || {}).word);
    var offline = payload.offlineEn || null;

    var headword =
      extractInlineText(ecWord["return-phrase"]) ||
      extractInlineText(simpleWord["return-phrase"]) ||
      (offline ? offline.word : "") ||
      payload.query;

    var ukphone = ecWord.ukphone || simpleWord.ukphone || "";
    var usphone = ecWord.usphone || simpleWord.usphone || "";
    var examTypes = asArr(ec.exam_type);
    var wfs = asArr(ecWord.wfs).map(function (x) { return x.wf || x; }).filter(function (x) { return x && x.name && x.value; });

    // Primary meanings from ec.word.trs
    var meanings = [];
    asArr(ecWord.trs).forEach(function (trObj) {
      asArr(trObj.tr).forEach(function (inner) {
        var line = extractInlineText((inner && inner.l) || inner);
        if (line) meanings.push(splitPosAndSenses(line));
      });
    });

    // If online ec had no entries, fall back to offline lexicon or expand_ec
    if (meanings.length === 0 && offline && offline.trs) {
      asArr(offline.trs).forEach(function (t) {
        var senses = String(t.tran || "").split(/[；;]+/).map(function (s) { return s.trim(); }).filter(Boolean);
        meanings.push({ pos: t.pos || "", senses: senses });
      });
    }

    // Detailed Oxford/Collins senses
    var detailedSenses = [];
    expandList.forEach(function (posBlock) {
      var blockPos = posBlock.pos || "";
      asArr(posBlock.transList).forEach(function (tl) {
        var content = tl.content || {};
        var dPos = content.detailPos || blockPos;
        var trans = tl.trans || "";
        var sents = asArr(content.sents).slice(0, 2);
        if (trans) {
          detailedSenses.push({ pos: dPos, trans: trans, sents: sents });
        }
      });
    });

    if (meanings.length === 0 && detailedSenses.length > 0) {
      detailedSenses.forEach(function (ds) {
        meanings.push({ pos: ds.pos, senses: [ds.trans] });
      });
    }

    var phrases = asArr((yd.phrs || {}).phrs).slice(0, 12);
    var synos = asArr((yd.syno || {}).synos).slice(0, 8);
    var blng = asArr((yd.blng_sents_part || {})["sentence-pair"]).slice(0, 8);
    var webTrans = asArr((yd.web_trans || {})["web-translation"]).slice(0, 6);

    return {
      headword: headword,
      ukphone: ukphone,
      usphone: usphone,
      examTypes: examTypes,
      wfs: wfs,
      meanings: meanings,
      detailedSenses: detailedSenses,
      phrases: phrases,
      synos: synos,
      blng: blng,
      webTrans: webTrans,
      sentenceTrans: payload.sentenceTrans || "",
      sentenceEngine: payload.sentenceEngine || ""
    };
  }

  function extractChineseData(payload) {
    var yd = payload.youdao || {};
    var ceWord = asArr((yd.ce || {}).word)[0] || {};
    var ceNew = yd.ce_new || {};
    var ceNewWord = asArr(ceNew.word)[0] || {};
    var simpleWord = asArr((yd.simple || {}).word)[0] || {};
    var offlineList = asArr(payload.offlineZh);

    var pinyin = ceWord.phone || ceNewWord.phone || simpleWord.phone || "";
    var candidates = [];
    var seenEn = {};

    // Parse ce.word.trs (handles BOTH direct '#text' shape AND nested 'tr -> l' shape)
    asArr(ceWord.trs).forEach(function (item) {
      var subList = item.tr ? asArr(item.tr) : [item];
      subList.forEach(function (sub) {
        var l = sub.l || sub;
        var pos = l.pos || sub.pos || "";
        var enWord = "";
        if (l["#text"] !== undefined) {
          enWord = String(l["#text"]);
        } else if (l.i !== undefined) {
          enWord = extractInlineText(l.i);
        }
        enWord = enWord.trim();
        var backTran = l["#tran"] || sub["#tran"] || "";
        if (enWord) {
          var key = enWord.toLowerCase();
          if (!seenEn[key]) {
            seenEn[key] = true;
            candidates.push({ word: enWord, pos: pos, tran: backTran });
          }
        }
      });
    });

    // Merge ce_new (新汉英大辞典) definitions & examples
    var ceNewEntries = [];
    asArr(ceNewWord.trs).forEach(function (trWrap) {
      asArr(trWrap.tr).forEach(function (tr) {
        var lText = extractInlineText(tr.l).trim();
        var exams = asArr(tr.exam).map(function (ex) {
          var iObj = ex.i || ex;
          return {
            en: extractInlineText(iObj.f).trim(),
            zh: extractInlineText(iObj.n).trim()
          };
        }).filter(function (x) { return x.en || x.zh; });
        if (lText) ceNewEntries.push({ text: lText, exams: exams });
      });
    });

    // Merge offline reverse entries if online dictionary was thin or offline
    offlineList.forEach(function (off) {
      if (off && off.word && !seenEn[off.word.toLowerCase()]) {
        seenEn[off.word.toLowerCase()] = true;
        candidates.push({ word: off.word, pos: off.pos || "", tran: off.tran || "" });
      }
    });

    var webTrans = [];
    asArr((yd.web_trans || {})["web-translation"]).forEach(function (wt) {
      asArr(wt.trans).forEach(function (t) {
        if (t && t.value && webTrans.length < 10) {
          webTrans.push(t.value);
        }
      });
    });

    var blng = asArr((yd.blng_sents_part || {})["sentence-pair"]).slice(0, 6);

    return {
      query: payload.query,
      pinyin: pinyin,
      candidates: candidates,
      ceNewEntries: ceNewEntries,
      webTrans: webTrans,
      blng: blng,
      sentenceTrans: payload.sentenceTrans || "",
      sentenceEngine: payload.sentenceEngine || ""
    };
  }

  function renderEnglishResult(payload) {
    var d = extractEnglishData(payload);
    var html = [];

    // Compact Inline Header
    html.push('<div class="word-head">');
    html.push('<div class="word-title-wrap">');
    html.push('<div class="phonetic-row">');
    html.push('<span class="word-title">' + esc(d.headword) + "</span>");

    if (d.ukphone || d.usphone || !payload.isSentence) {
      if (d.ukphone) {
        html.push(
          '<button class="phonetic-btn" data-speak="' + esc(d.headword) + '" data-vtype="1">' +
          '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"></polygon><path d="M15.54 8.46a5 5 0 0 1 0 7.07"></path></svg>' +
          "英 /" + esc(d.ukphone) + "/</button>"
        );
      }
      if (d.usphone) {
        html.push(
          '<button class="phonetic-btn" data-speak="' + esc(d.headword) + '" data-vtype="2">' +
          '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"></polygon><path d="M15.54 8.46a5 5 0 0 1 0 7.07"></path></svg>' +
          "美 /" + esc(d.usphone) + "/</button>"
        );
      }
      if (!d.ukphone && !d.usphone) {
        html.push(
          '<button class="phonetic-btn" data-speak="' + esc(d.headword) + '" data-vtype="2">' +
          '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"></polygon><path d="M15.54 8.46a5 5 0 0 1 0 7.07"></path></svg>' +
          "发音</button>"
        );
      }
    }
    html.push("</div>");

    if (payload.isPreview || !payload.onlineOk) {
      html.push('<div class="tag-row">');
      if (payload.isPreview) {
        html.push('<span class="status-tag">本地词库 · 联网补充中</span>');
      } else if (!payload.onlineOk) {
        html.push('<span class="status-tag">离线词库</span>');
      }
      html.push("</div>");
    }

    html.push("</div>"); // word-title-wrap
    html.push('<div class="head-actions">');
    html.push('<button class="mini-action" data-copy="' + esc(d.headword) + '">复制</button>');
    html.push("</div>");
    html.push("</div>"); // word-head

    // Sentence translation if applicable
    if (d.sentenceTrans && (payload.isSentence || d.meanings.length === 0)) {
      html.push('<div class="sentence-box">');
      html.push('<div class="sentence-text">' + esc(d.sentenceTrans) + "</div>");
      html.push('<div class="sentence-footer">');
      html.push("<span>" + esc(d.sentenceEngine || "双语翻译") + "</span>");
      html.push('<button class="mini-action" data-copy="' + esc(d.sentenceTrans) + '">复制译文</button>');
      html.push("</div></div>");
    }

    // All Chinese meanings (Primary)
    if (d.meanings.length > 0) {
      html.push('<div class="meaning-list">');
      d.meanings.forEach(function (m) {
        html.push('<div class="meaning-row">');
        if (m.pos) {
          html.push('<span class="pos-badge">' + esc(m.pos) + "</span>");
        }
        html.push('<div class="sense-items">');
        m.senses.forEach(function (s) {
          html.push('<span class="sense-chip">' + esc(s) + "</span>");
        });
        html.push("</div></div>");
      });
      html.push("</div>");
    }

    // Word forms
    if (d.wfs.length > 0) {
      html.push('<div class="wf-bar">');
      d.wfs.forEach(function (w) {
        html.push('<span class="wf-item">' + esc(w.name) + ":<strong>" + esc(w.value) + "</strong></span>");
      });
      html.push("</div>");
    }

    // Tabs for Detailed Senses / Phrases / Examples / Web Meanings
    var tabs = [];
    if (d.detailedSenses.length > 0) tabs.push({ id: "detail", label: "深度释义 (" + d.detailedSenses.length + ")" });
    if (d.phrases.length > 0) tabs.push({ id: "phrs", label: "短语搭配 (" + d.phrases.length + ")" });
    if (d.blng.length > 0) tabs.push({ id: "sents", label: "双语例句 (" + d.blng.length + ")" });
    if (d.synos.length > 0) tabs.push({ id: "syno", label: "同近义词" });
    if (d.webTrans.length > 0) tabs.push({ id: "web", label: "网络扩展" });

    if (tabs.length > 0) {
      if (state.activeTab && !tabs.some(function (t) { return t.id === state.activeTab; })) {
        state.activeTab = "";
      }
      html.push('<div class="detail-tabs">');
      tabs.forEach(function (t) {
        html.push(
          '<button class="tab-btn' +
            (state.activeTab === t.id ? " active" : "") +
            '" data-tab="' +
            t.id +
            '">' +
            esc(t.label) +
            "</button>"
        );
      });
      html.push("</div>");

      if (state.activeTab) {
        html.push('<div class="tab-body">');
        if (state.activeTab === "detail") {
          d.detailedSenses.forEach(function (ds, idx) {
            html.push('<div class="expand-item">');
            html.push('<div class="expand-head">' + (idx + 1) + ". " + (ds.pos ? "[" + esc(ds.pos) + "] " : "") + esc(ds.trans) + "</div>");
            ds.sents.forEach(function (st) {
              html.push('<div class="expand-sent">' + escKeepBold(st.sentOrig || "") + "<br/>" + esc(st.sentTrans || "") + "</div>");
            });
            html.push("</div>");
          });
        } else if (state.activeTab === "phrs") {
          html.push('<div class="phrase-grid">');
          d.phrases.forEach(function (p) {
            html.push(
              '<div class="phrase-card"><span class="phrase-hw" data-lookup="' +
                esc(p.headword) +
                '">' +
                esc(p.headword) +
                '</span><span class="phrase-tr">' +
                esc(p.translation) +
                "</span></div>"
            );
          });
          html.push("</div>");
        } else if (state.activeTab === "sents") {
          d.blng.forEach(function (s) {
            html.push(
              '<div class="expand-item"><div class="expand-sent">' +
                escKeepBold(s["sentence-eng"] || s.sentence || "") +
                '</div><div class="expand-sent">' +
                esc(s["sentence-translation"] || "") +
                "</div></div>"
            );
          });
        } else if (state.activeTab === "syno") {
          d.synos.forEach(function (sy) {
            html.push('<div class="meaning-row">');
            if (sy.pos) html.push('<span class="pos-badge">' + esc(sy.pos) + "</span>");
            html.push('<div class="sense-items">');
            asArr(sy.ws).forEach(function (w) {
              html.push('<button class="en-link-word" data-lookup="' + esc(w) + '">' + esc(w) + "</button>");
            });
            if (sy.tran) html.push('<span style="color:var(--text-muted);font-size:11px;">(' + esc(sy.tran) + ")</span>");
            html.push("</div></div>");
          });
        } else if (state.activeTab === "web") {
          d.webTrans.forEach(function (wt) {
            var vals = asArr(wt.trans).map(function (x) { return x.value; }).filter(Boolean);
            if (vals.length) {
              html.push(
                '<div class="phrase-card"><span class="phrase-hw" data-lookup="' +
                  esc(wt.key || "") +
                  '">' +
                  esc(wt.key || "") +
                  '</span><span class="phrase-tr">' +
                  esc(vals.join("；")) +
                  "</span></div>"
              );
            }
          });
        }
        html.push("</div>");
      }
    }

    if (d.meanings.length === 0 && !d.sentenceTrans && !payload.isPreview) {
      html.push('<div class="empty-state">未找到该英文词汇释义，请检查拼写或尝试联网查询。</div>');
    }

    resultPanel.innerHTML = html.join("");
    resultPanel.classList.remove("hidden");

    if (!payload.isPreview && (d.meanings.length > 0 || d.sentenceTrans)) {
      var summary = d.sentenceTrans || (d.meanings[0] ? d.meanings[0].senses.slice(0, 2).join("；") : "");
      addHistory(d.headword, summary);
    }
  }

  function renderChineseResult(payload) {
    var d = extractChineseData(payload);
    var html = [];

    // Compact Inline Header for Chinese
    html.push('<div class="word-head">');
    html.push('<div class="phonetic-row">');
    html.push('<span class="word-title">' + esc(d.query) + "</span>");
    if (d.pinyin) html.push('<span class="status-tag">[' + esc(d.pinyin) + "]</span>");
    if (payload.isPreview) {
      html.push('<span class="status-tag">联网补充中</span>');
    } else if (!payload.onlineOk) {
      html.push('<span class="status-tag">离线反查</span>');
    }
    html.push("</div>");
    html.push('<div class="head-actions">');
    html.push('<button class="mini-action" data-copy="' + esc(d.query) + '">复制</button>');
    html.push("</div></div>");

    // Natural English Translation Banner (shown when sentence or when no word candidates or differs cleanly)
    if (d.sentenceTrans && (payload.isSentence || d.candidates.length === 0)) {
      html.push('<div class="sentence-box">');
      html.push('<div class="sentence-text">' + esc(d.sentenceTrans) + "</div>");
      html.push('<div class="sentence-footer">');
      html.push("<span>" + esc(d.sentenceEngine || "英语翻译") + "</span>");
      html.push('<div style="display:flex;gap:5px;">');
      html.push('<button class="mini-action" data-speak="' + esc(d.sentenceTrans) + '" data-vtype="2">朗读</button>');
      html.push('<button class="mini-action" data-copy="' + esc(d.sentenceTrans) + '">复制</button>');
      html.push("</div></div></div>");
    }

    // All English Word Equivalents
    if (d.candidates.length > 0) {
      html.push('<div class="zh-en-list">');
      d.candidates.forEach(function (c) {
        html.push('<div class="zh-en-card">');
        html.push('<div class="zh-en-top">');
        html.push('<div class="zh-en-left">');
        if (c.pos) html.push('<span class="pos-badge">' + esc(c.pos) + "</span>");
        html.push('<button class="en-link-word" data-lookup="' + esc(c.word) + '">' + esc(c.word) + "</button>");
        html.push("</div>");
        html.push('<div style="display:flex;gap:4px;">');
        html.push('<button class="mini-action" data-speak="' + esc(c.word) + '" data-vtype="2">发音</button>');
        html.push('<button class="mini-action" data-copy="' + esc(c.word) + '">复制</button>');
        html.push("</div></div>");
        if (c.tran) {
          html.push('<div class="zh-back-tran">' + esc(c.tran) + "</div>");
        }
        html.push("</div>");
      });
      html.push("</div>");
    }

    // Compact collapsible tabs for Chinese extra sections
    var zhTabs = [];
    if (d.ceNewEntries.length > 0) zhTabs.push({ id: "cenew", label: "词典详释 (" + d.ceNewEntries.length + ")" });
    if (d.webTrans.length > 0) zhTabs.push({ id: "zhweb", label: "更多表达" });
    if (d.blng.length > 0) zhTabs.push({ id: "zhsents", label: "双语例句 (" + d.blng.length + ")" });

    if (zhTabs.length > 0) {
      if (state.activeTab && !zhTabs.some(function (t) { return t.id === state.activeTab; })) {
        state.activeTab = "";
      }
      html.push('<div class="detail-tabs">');
      zhTabs.forEach(function (t) {
        html.push(
          '<button class="tab-btn' +
            (state.activeTab === t.id ? " active" : "") +
            '" data-tab="' +
            t.id +
            '">' +
            esc(t.label) +
            "</button>"
        );
      });
      html.push("</div>");

      if (state.activeTab) {
        html.push('<div class="tab-body">');
        if (state.activeTab === "cenew") {
          d.ceNewEntries.slice(0, 5).forEach(function (en) {
            html.push('<div class="expand-item">');
            html.push('<div class="expand-head">' + esc(en.text) + "</div>");
            en.exams.slice(0, 2).forEach(function (ex) {
              html.push('<div class="expand-sent">' + esc(ex.zh) + " → " + esc(ex.en) + "</div>");
            });
            html.push("</div>");
          });
        } else if (state.activeTab === "zhweb") {
          html.push('<div class="wf-bar">');
          d.webTrans.forEach(function (wt) {
            html.push('<button class="wf-item" style="border:none;cursor:pointer;font-family:inherit;color:var(--accent);" data-lookup="' + esc(wt) + '">' + esc(wt) + "</button>");
          });
          html.push("</div>");
        } else if (state.activeTab === "zhsents") {
          d.blng.slice(0, 4).forEach(function (s) {
            html.push(
              '<div class="expand-item"><div class="expand-sent">' +
                escKeepBold(s["sentence-eng"] || s.sentence || "") +
                '</div><div class="expand-sent">' +
                esc(s["sentence-translation"] || "") +
                "</div></div>"
            );
          });
        }
        html.push("</div>");
      }
    }

    if (!d.sentenceTrans && d.candidates.length === 0 && d.ceNewEntries.length === 0 && !payload.isPreview) {
      html.push('<div class="empty-state">未查询到对应的英语翻译，请检查网络或尝试换一种中文表述。</div>');
    }

    resultPanel.innerHTML = html.join("");
    resultPanel.classList.remove("hidden");

    if (!payload.isPreview && (d.sentenceTrans || d.candidates.length > 0)) {
      var summary = d.sentenceTrans || (d.candidates[0] ? d.candidates[0].word : "");
      addHistory(d.query, summary);
    }
  }

  function renderLookupResult(payload) {
    if (!payload || payload.reqId !== state.reqSeq) return;
    if (payload.isPreview && state.lastResult && !state.lastResult.isPreview && state.lastResult.reqId === payload.reqId) {
      return;
    }
    state.lastResult = payload;
    if (payload.lang === "zh") {
      renderChineseResult(payload);
    } else {
      renderEnglishResult(payload);
    }
    syncWindowSize();
  }

  // Event Listeners
  topBar.addEventListener("mousedown", function (e) {
    if (e.button === 0 && !e.target.closest("[data-no-drag], button, input")) {
      postHost({ type: "drag" });
    }
  });

  var isComposing = false;

  function onSearchChanged() {
    if (isComposing) return;
    var val = searchInput.value;
    updateDetectBadge(val.trim());

    if (!val.trim()) {
      clearTimeout(searchTimer);
      clearTimeout(suggestTimer);
      clearAll();
      return;
    }

    clearTimeout(suggestTimer);
    suggestTimer = setTimeout(function () {
      if (isComposing) return;
      state.suggestSeq += 1;
      postHost({ type: "suggest", query: val.trim(), reqId: state.suggestSeq });
    }, 150);

    if (state.config.autoSearch) {
      clearTimeout(searchTimer);
      searchTimer = setTimeout(function () {
        if (!isComposing) triggerLookup(val.trim(), true);
      }, 520);
    }
  }

  searchInput.addEventListener("compositionstart", function () {
    isComposing = true;
    clearTimeout(searchTimer);
    clearTimeout(suggestTimer);
  });

  searchInput.addEventListener("compositionend", function () {
    isComposing = false;
    onSearchChanged();
  });

  searchInput.addEventListener("input", onSearchChanged);

  searchInput.addEventListener("keydown", function (e) {
    if (e.key === "ArrowDown" && !suggestPanel.classList.contains("hidden")) {
      e.preventDefault();
      if (state.suggestItems.length > 0) {
        state.suggestIndex = (state.suggestIndex + 1) % state.suggestItems.length;
        highlightSuggest();
      }
    } else if (e.key === "ArrowUp" && !suggestPanel.classList.contains("hidden")) {
      e.preventDefault();
      if (state.suggestItems.length > 0) {
        state.suggestIndex = (state.suggestIndex - 1 + state.suggestItems.length) % state.suggestItems.length;
        highlightSuggest();
      }
    } else if (e.key === "Enter") {
      e.preventDefault();
      clearTimeout(searchTimer);
      if (state.suggestIndex >= 0 && state.suggestItems[state.suggestIndex]) {
        searchInput.value = state.suggestItems[state.suggestIndex].entry;
        updateDetectBadge(searchInput.value);
      }
      triggerLookup(searchInput.value);
    } else if (e.key === "Escape") {
      e.preventDefault();
      if (!suggestPanel.classList.contains("hidden")) {
        hideSuggestions();
      } else if (searchInput.value) {
        clearAll();
      } else if (state.settingsOpen) {
        toggleSettingsPanel(false);
      }
    }
  });

  function highlightSuggest() {
    var nodes = suggestPanel.querySelectorAll(".suggest-item");
    nodes.forEach(function (el, idx) {
      el.classList.toggle("active", idx === state.suggestIndex);
    });
  }

  suggestPanel.addEventListener("click", function (e) {
    var item = e.target.closest(".suggest-item");
    if (!item) return;
    var q = item.getAttribute("data-q");
    searchInput.value = q;
    updateDetectBadge(q);
    triggerLookup(q);
  });

  resultPanel.addEventListener("click", function (e) {
    var tabBtn = e.target.closest("[data-tab]");
    if (tabBtn) {
      var clickedTab = tabBtn.getAttribute("data-tab");
      state.activeTab = state.activeTab === clickedTab ? "" : clickedTab;
      if (state.lastResult) renderLookupResult(state.lastResult);
      return;
    }
    var speakBtn = e.target.closest("[data-speak]");
    if (speakBtn) {
      speakText(speakBtn.getAttribute("data-speak"), Number(speakBtn.getAttribute("data-vtype") || 2));
      return;
    }
    var copyBtn = e.target.closest("[data-copy]");
    if (copyBtn) {
      copyToClipboard(copyBtn.getAttribute("data-copy"));
      return;
    }
    var lookupBtn = e.target.closest("[data-lookup]");
    if (lookupBtn) {
      var targetQ = lookupBtn.getAttribute("data-lookup");
      searchInput.value = targetQ;
      updateDetectBadge(targetQ);
      triggerLookup(targetQ);
    }
  });

  historyList.addEventListener("click", function (e) {
    var btn = e.target.closest("[data-q]");
    if (!btn) return;
    var q = btn.getAttribute("data-q");
    searchInput.value = q;
    updateDetectBadge(q);
    triggerLookup(q);
  });

  goBtn.addEventListener("click", function () {
    clearTimeout(searchTimer);
    triggerLookup(searchInput.value);
  });

  clearBtn.addEventListener("click", clearAll);
  settingsBtn.addEventListener("click", function () { toggleSettingsPanel(); });
  closeSettingsBtn.addEventListener("click", function () { toggleSettingsPanel(false); });
  settingsTabs.addEventListener("click", function (e) {
    var btn = e.target.closest("[data-stab]");
    if (!btn) return;
    switchSettingsTab(btn.getAttribute("data-stab"));
  });

  clearHistoryBtn.addEventListener("click", function () {
    state.history = [];
    postHost({ type: "saveHistory", data: [] });
    renderHistory();
  });

  snapTopRightBtn.addEventListener("click", function () {
    postHost({ type: "snapTopRight" });
    showToast("已贴回右上角");
  });
  minBtn.addEventListener("click", function () { postHost({ type: "minimize" }); });
  closeBtn.addEventListener("click", function () { postHost({ type: "close" }); });

  // Style Panel Controls
  document.getElementById("themeGrid").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-theme]");
    if (!btn) return;
    state.config.theme = btn.getAttribute("data-theme");
    applyConfig(true);
  });

  document.getElementById("fontGrid").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-font]");
    if (!btn) return;
    state.config.fontFamily = btn.getAttribute("data-font");
    applyConfig(true);
  });

  document.getElementById("inputStyleGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-input]");
    if (!btn) return;
    state.config.inputStyle = btn.getAttribute("data-input");
    applyConfig(true);
  });

  document.getElementById("sizeGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-size]");
    if (!btn) return;
    state.config.fontSize = btn.getAttribute("data-size");
    applyConfig(true);
  });

  document.getElementById("widthGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-width]");
    if (!btn) return;
    state.config.width = Number(btn.getAttribute("data-width"));
    applyConfig(true);
  });

  document.getElementById("heightGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-maxh]");
    if (!btn) return;
    state.config.maxHeight = Number(btn.getAttribute("data-maxh"));
    applyConfig(true);
  });

  opacitySlider.addEventListener("input", function () {
    var val = Number(opacitySlider.value) / 100.0;
    state.config.opacity = val;
    opacityValue.textContent = opacitySlider.value + "%";
    postHost({ type: "setOpacity", value: val });
  });

  opacitySlider.addEventListener("change", function () {
    postHost({ type: "saveConfig", data: state.config });
  });

  selectTranslateToggle.addEventListener("change", function () {
    state.config.selectionTranslate = selectTranslateToggle.checked;
    applyConfig(true);
  });

  selectFollowToggle.addEventListener("change", function () {
    state.config.selectionFollow = selectFollowToggle.checked;
    applyConfig(true);
  });

  artFontTitleOnlyToggle.addEventListener("change", function () {
    state.config.artFontTitleOnly = artFontTitleOnlyToggle.checked;
    applyConfig(true);
    showToast(artFontTitleOnlyToggle.checked ? "正文已切换标准清晰字体" : "全局使用统一字体");
  });

  document.getElementById("selectionModeGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-selmode]");
    if (!btn) return;
    state.config.selectionMode = btn.getAttribute("data-selmode");
    applyConfig(true);
    var labelMap = { direct: "直接划词翻译", icon: "悬浮译标模式", ctrl: "按住 Ctrl 划词" };
    showToast("已切至: " + (labelMap[state.config.selectionMode] || "直接划词"));
  });

  document.getElementById("selectionLangGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-sellang]");
    if (!btn) return;
    state.config.selectionLang = btn.getAttribute("data-sellang");
    applyConfig(true);
    var langMap = { both: "中英双语均识别", zh: "划词仅识别中文", en: "划词只识别英文" };
    showToast(langMap[state.config.selectionLang] || "中英双语均识别");
  });

  autoCollapseToggle.addEventListener("change", function () {
    state.config.autoCollapseOnBlur = autoCollapseToggle.checked;
    applyConfig(true);
  });

  autoTopOnHoldToggle.addEventListener("change", function () {
    state.config.autoTopOnHold = autoTopOnHoldToggle.checked;
    applyConfig(true);
  });

  var ignoreSaveTimer = null;
  ignoredAppsInput.addEventListener("input", function () {
    state.config.ignoredApps = ignoredAppsInput.value;
    postHost({ type: "setIgnoredApps", value: ignoredAppsInput.value });
    clearTimeout(ignoreSaveTimer);
    ignoreSaveTimer = setTimeout(function () {
      postHost({ type: "saveConfig", data: state.config });
    }, 450);
  });

  document.getElementById("startupPosGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-posmode]");
    if (!btn) return;
    state.config.startupPosMode = btn.getAttribute("data-posmode");
    applyConfig(true);
  });

  document.getElementById("hotkeyGroup").addEventListener("click", function (e) {
    var btn = e.target.closest("[data-hotkey]");
    if (!btn) return;
    var spec = btn.getAttribute("data-hotkey");
    state.config.hotkey = spec;
    postHost({ type: "setHotkey", value: spec });
    applyConfig(true);
  });

  closeToTrayToggle.addEventListener("change", function () {
    state.config.closeToTray = closeToTrayToggle.checked;
    applyConfig(true);
  });

  autoStartToggle.addEventListener("change", function () {
    state.config.autoStart = autoStartToggle.checked;
    postHost({ type: "setAutoStart", value: autoStartToggle.checked });
    applyConfig(true);
  });

  function onHistoryToggleChanged(checked) {
    state.config.saveHistory = checked;
    applyConfig(true);
    showToast(checked ? "已开启查询历史记录" : "已暂停记录查询历史");
  }

  saveHistoryToggle.addEventListener("change", function () {
    onHistoryToggleChanged(saveHistoryToggle.checked);
  });

  saveHistoryQuickToggle.addEventListener("change", function () {
    onHistoryToggleChanged(saveHistoryQuickToggle.checked);
  });

  autoSearchToggle.addEventListener("change", function () {
    state.config.autoSearch = autoSearchToggle.checked;
    applyConfig(true);
  });

  alwaysOnTopToggle.addEventListener("change", function () {
    state.config.alwaysOnTop = alwaysOnTopToggle.checked;
    applyConfig(true);
  });

  // Host Messages
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", function (e) {
      var msg = e.data;
      if (!msg || !msg.type) return;

      if (msg.type === "initState") {
        state.hostReady = true;
        if (msg.config && typeof msg.config === "object") {
          state.config = Object.assign({}, DEFAULT_CONFIG, msg.config);
        }
        if (msg.startupHoldPromoted) {
          state.config.alwaysOnTop = true;
        }
        if (msg.autoStart !== undefined) {
          state.config.autoStart = !!msg.autoStart;
        }
        if (msg.hotkey) {
          state.config.hotkey = msg.hotkey;
        }
        if (msg.windowX !== undefined) state.config.savedX = msg.windowX;
        if (msg.windowY !== undefined) state.config.savedY = msg.windowY;
        if (Array.isArray(msg.history)) {
          state.history = msg.history;
        }
        updateHotkeyHint(msg.hotkey, msg.hotkeyOk !== false);
        applyConfig(false);
        if (msg.initialQuery) {
          searchInput.value = msg.initialQuery;
          updateDetectBadge(msg.initialQuery);
          triggerLookup(msg.initialQuery);
        } else {
          searchInput.focus();
        }
      } else if (msg.type === "hotkeyStatus") {
        updateHotkeyHint(msg.spec, !!msg.ok);
        if (msg.spec && msg.spec !== "off" && !msg.ok) {
          showToast(msg.spec + " 已被其他软件占用，请换一个组合");
        } else if (msg.spec && msg.spec !== "off" && msg.ok) {
          showToast("全局快捷键已设为 " + msg.spec);
        } else if (msg.spec === "off") {
          showToast("已关闭全局快捷键");
        }
      } else if (msg.type === "autoStartStatus") {
        state.config.autoStart = !!msg.enabled;
        autoStartToggle.checked = !!msg.enabled;
        if (msg.ok) {
          showToast(msg.enabled ? "已开启开机自启动" : "已取消开机自启动");
        }
      } else if (msg.type === "windowPosSaved") {
        state.config.savedX = msg.x;
        state.config.savedY = msg.y;
      } else if (msg.type === "collapseOverlay") {
        if (state.settingsOpen) toggleSettingsPanel(false);
        if (!suggestPanel.classList.contains("hidden")) hideSuggestions();
        if (!resultPanel.classList.contains("hidden")) {
          resultPanel.classList.add("hidden");
          syncWindowSize();
        }
      } else if (msg.type === "lookupResult") {
        renderLookupResult(msg);
      } else if (msg.type === "suggestResult") {
        if (msg.reqId === state.suggestSeq && searchInput.value.trim() && state.activeQuery !== searchInput.value.trim()) {
          if (!state.lastResult || state.lastResult.query !== searchInput.value.trim()) {
            renderSuggestions(msg.items);
          }
        }
      } else if (msg.type === "audioData") {
        audioPlayer.pause();
        audioPlayer.src = msg.value;
        audioPlayer.play().catch(function () {});
      } else if (msg.type === "audioFallback") {
        if (window.speechSynthesis && msg.value) {
          var utt = new SpeechSynthesisUtterance(msg.value);
          utt.lang = containsChinese(msg.value) ? "zh-CN" : "en-US";
          window.speechSynthesis.speak(utt);
        }
      } else if (msg.type === "externalSelection") {
        if (msg.query) {
          clearTimeout(searchTimer);
          clearTimeout(suggestTimer);
          searchInput.value = msg.query;
          updateDetectBadge(msg.query);
          triggerLookup(msg.query, false);
        }
      } else if (msg.type === "selectionTranslateChanged") {
        state.config.selectionTranslate = !!msg.value;
        applyConfig(true);
        showToast(state.config.selectionTranslate ? "已开启鼠标划词翻译" : "已暂停鼠标划词翻译");
      } else if (msg.type === "selectionLangChanged") {
        state.config.selectionLang = msg.value || "both";
        applyConfig(true);
        var langMap = { both: "划词识别：中英双语", zh: "划词仅识别中文", en: "划词只识别英文" };
        showToast(langMap[state.config.selectionLang] || "划词识别：中英双语");
      } else if (msg.type === "topMostChanged") {
        state.config.alwaysOnTop = !!msg.value;
        applyConfig(true);
      } else if (msg.type === "focusInput") {
        searchInput.focus();
        searchInput.select();
      }
    });
  }

  function updateSelectionLangHint(lang) {
    if (!selectionLangDesc) return;
    if (lang === "zh") {
      selectionLangDesc.textContent = "当前：仅识别含中文的内容进行中译英（忽略纯英文划词）";
    } else if (lang === "en") {
      selectionLangDesc.textContent = "当前：只识别纯英文单词或句子进行英译中（忽略含中文划词）";
    } else {
      selectionLangDesc.textContent = "当前：中英双语均识别并自动互译";
    }
  }

  function updateHotkeyHint(spec, ok) {
    if (!hotkeyStatusDesc) return;
    if (!spec || spec === "off") {
      hotkeyStatusDesc.textContent = "全局快捷键已关闭，可通过托盘图标随时打开";
      hotkeyStatusDesc.classList.remove("warn");
    } else if (!ok) {
      hotkeyStatusDesc.textContent = spec + " 注册失败（可能被其他程序占用），建议换用其他组合";
      hotkeyStatusDesc.classList.add("warn");
    } else {
      hotkeyStatusDesc.textContent = "已生效：按 " + spec + " 一键显示/隐藏轻译并聚焦输入";
      hotkeyStatusDesc.classList.remove("warn");
    }
  }

  applyConfig(false);
})();
