"use strict";

const $ = selector => document.querySelector(selector);
const dialog = $("#dialog");
const form = $("form");
const pageSize = 5;
const calls = [];
let people = [];
let page = 0;
let selectedCall;
let showingRequest = false;
let operation;
let busy = false;
let messageTimer;

function node(tag, text, className) {
  const element = document.createElement(tag);
  element.textContent = text;
  if (className) element.className = className;
  return element;
}

function notify(text) {
  clearTimeout(messageTimer);
  $("#message").textContent = text;
  messageTimer = setTimeout(() => $("#message").textContent = "", 3800);
}

async function perform(action) {
  if (busy) return;
  busy = true;
  $("#error").textContent = "";
  $("#confirm").disabled = true;
  $(".directory").setAttribute("aria-busy", "true");
  try {
    await action();
  } catch (error) {
    if (dialog.open) $("#error").textContent = error.message;
    else notify(error.message);
  } finally {
    busy = false;
    $("#confirm").disabled = false;
    $(".directory").removeAttribute("aria-busy");
    render();
  }
}

// Os dados e o histórico existem apenas nesta página. A API é a fonte dos cadastros.
async function api(method, path, body) {
  const start = performance.now();
  const call = { method, path, body, time: new Date().toLocaleTimeString("pt-BR") };
  try {
    const response = await fetch(path, {
      method,
      headers: body ? { "Content-Type": "application/json" } : {},
      body: JSON.stringify(body),
      signal: AbortSignal.timeout(10000)
    });
    call.status = response.status;
    call.label = [response.status, response.statusText].join(" ").trim();
    call.ok = response.ok;
    if (response.status !== 204) call.data = await response.json();
  } catch {
    call.ok = false;
    call.label = "Falha";
    call.data = { erro: "Sem resposta da API. Verifique a conexão e atualize a lista." };
  }
  call.duration = Math.round(performance.now() - start);
  calls.unshift(call);
  if (calls.length > 30) calls.pop();
  $("#connection").textContent = call.status ? "API online" : "API offline";
  $("#connection").className = call.status ? "online" : "offline";
  if (!call.ok) {
    inspect(call);
    const errors = Object.values(call.data?.errors ?? {}).flat();
    const missing = "Cadastro não encontrado. Atualize a lista.";
    throw new Error(call.status === 404 ? missing : errors[0] || call.data?.erro || "A API recusou a operação. Confira a resposta.");
  }
  return call;
}

function inspect(call, request = false) {
  selectedCall = call;
  showingRequest = request;
  $("#method").textContent = call.method;
  $("#method").dataset.method = call.method;
  $("#path").textContent = call.path;
  $("#status").textContent = call.label;
  $("#status").classList.toggle("failed", !call.ok);
  $("#duration").textContent = call.duration + " ms";
  $("#request").setAttribute("aria-pressed", request);
  $("#response").setAttribute("aria-pressed", !request);
  const content = request ? call.body : call.data;
  const text = content === undefined
    ? (request ? "Requisição sem corpo." : "Resposta sem conteúdo.")
    : JSON.stringify(content, null, 2);

  const code = $("#code");
  code.replaceChildren();
  code.scrollTop = 0;
  // Realça tokens sem inserir HTML recebido da API.
  for (const line of text.split("\n")) {
    const row = node("span", "", "line");
    const tokens = line.match(/"(?:\\.|[^"\\])*":?|\d+|[^"\d]+/g) ?? [];
    for (const token of tokens) {
      const kind = token.startsWith('"') ? (token.endsWith(":") ? "key" : "string")
        : /^\d/.test(token) ? "number" : "";
      row.append(node("span", token, kind));
    }
    code.append(row);
  }
}

$("#response").onclick = () => selectedCall && inspect(selectedCall);
$("#request").onclick = () => selectedCall && inspect(selectedCall, true);
$("#copy").onclick = async () => {
  if (!selectedCall) return;
  const data = showingRequest ? selectedCall.body : selectedCall.data;
  try {
    await navigator.clipboard.writeText(JSON.stringify(data, null, 2) ?? $("#code").innerText);
    notify("Conteúdo copiado.");
  } catch {
    notify("Selecione o conteúdo para copiar manualmente.");
  }
};
$("#history").onclick = () => {
  if (!calls.length || busy) return;
  $("#title").textContent = "Histórico da API";
  form.hidden = true;
  $("#calls").replaceChildren();
  for (const call of calls) {
    const button = node("button", "");
    button.append(node("code", call.method + " " + call.path), node("span", call.status || "Falha"), node("time", call.time));
    button.onclick = () => {
      inspect(call);
      dialog.close();
    };
    $("#calls").append(button);
  }
  dialog.showModal();
};

function actionButton(icon, label, person, action) {
  const button = node("button", "", icon === "trash" ? "delete" : "");
  button.title = label;
  button.setAttribute("aria-label", label + " " + person.nome);
  const svg = document.createElementNS("http://www.w3.org/2000/svg", "svg");
  svg.setAttribute("aria-hidden", "true");
  const use = document.createElementNS(svg.namespaceURI, "use");
  use.setAttribute("href", "#" + icon);
  svg.append(use);
  button.append(svg);
  button.onclick = action;
  return button;
}

function personRow(person) {
  const row = node("tr", "");
  row.dataset.id = person.id;
  const name = node("div", person.nome);
  name.append(node("small", "ID " + person.id));
  const parts = person.nome.split(/\s+/);
  const initials = parts[0][0] + (parts.length > 1 ? parts.at(-1)[0] : "");
  const profile = node("div", "", "person");
  const avatar = node("span", initials.toUpperCase(), "avatar c" + ((person.id - 1) % 5));
  avatar.setAttribute("aria-hidden", "true");
  profile.append(avatar, name);
  const actions = node("div", "", "actions");
  actions.append(
    actionButton("eye", "Consultar", person, () => perform(async () => {
      const call = await api("GET", "/Pessoa/" + person.id);
      inspect(call);
      $(".inspector").scrollIntoView({ block: "nearest" });
    })),
    actionButton("edit", "Editar", person, () => openForm("PUT", person)),
    actionButton("trash", "Excluir", person, () => openForm("DELETE", person))
  );
  const sex = { F: "Feminino", M: "Masculino" }[person.sexo.toUpperCase()] ?? person.sexo;
  for (const value of [profile, person.idade + (person.idade === 1 ? " ano" : " anos"), sex, actions]) {
    const cell = node("td", "");
    cell.append(value);
    row.append(cell);
  }
  return row;
}

function normalize(value) {
  return value.toLowerCase().normalize("NFD").replace(/\p{M}/gu, "");
}

function render() {
  const term = normalize($("#filter").value.trim());
  const matches = people.filter(p => normalize(p.nome).includes(term) || String(p.id) === term);
  page = Math.max(0, Math.min(page, Math.ceil(matches.length / pageSize) - 1));
  const start = page * pageSize;
  const batch = matches.slice(start, start + pageSize);
  $("#count").textContent = people.length;
  const focused = document.activeElement;
  const focusedId = focused.closest("tr")?.dataset.id;
  const actionIndex = focusedId ? [...focused.parentElement.children].indexOf(focused) : -1;
  $("tbody").replaceChildren(...batch.map(personRow));
  if (focusedId) {
    const buttons = document.querySelectorAll(`tr[data-id="${focusedId}"] button`);
    (buttons[actionIndex] ?? $("#filter")).focus({ preventScroll: true });
  }
  $("table").hidden = $(".paging").hidden = !batch.length;
  $("#empty").hidden = !!batch.length;
  $("#range").textContent = (start + 1) + "–" + (start + batch.length) + " de " + matches.length + (matches.length === 1 ? " pessoa" : " pessoas");
  $("#back").disabled = page === 0;
  $("#forward").disabled = start + pageSize >= matches.length;
  if (!batch.length) {
    const offline = $("#connection").classList.contains("offline");
    $("#empty-title").textContent = offline ? "API indisponível" : term ? "Nenhum resultado" : "Nenhuma pessoa cadastrada";
    $("#hint").textContent = offline ? "Verifique a conexão e atualize a lista." : term ? "Tente outro nome ou ID." : "Cadastre uma pessoa ou comece com dados fictícios.";
    $("#examples").hidden = !!term || offline;
  }
}

async function refresh(preserve, focusId) {
  const list = await api("GET", "/Pessoa");
  people = list.data;
  const index = people.findIndex(p => p.id === focusId);
  if (index >= 0) page = Math.floor(index / pageSize);
  inspect(preserve ?? list);
}

$("#refresh").onclick = () => perform(() => refresh());
$("#back").onclick = () => { page--; render(); };
$("#forward").onclick = () => { page++; render(); };
$("#filter").oninput = () => { page = 0; render(); };
$("#examples").onclick = () => perform(async () => {
  const examples = [
    ["Ana Martins", 28, "F"], ["Bruno Costa", 34, "M"], ["Camila Rocha", 25, "F"],
    ["Diego Santos", 41, "M"], ["Elisa Nunes", 32, "F"]
  ];
  $("#examples").disabled = true;
  try {
    for (const [nome, idade, sexo] of examples) {
      const call = await api("POST", "/Pessoa", { nome, idade, sexo });
      people.push(call.data);
    }
    await refresh();
    notify("5 pessoas cadastradas na API.");
  } finally {
    $("#examples").disabled = false;
  }
});

function openForm(method, person) {
  if (busy) return;
  operation = { method, person };
  const deleting = method === "DELETE";
  $("#calls").replaceChildren();
  form.hidden = false;
  form.reset();
  $("#error").textContent = "";
  $("#title").textContent = deleting ? "Excluir pessoa?" : person ? "Editar pessoa" : "Nova pessoa";
  $("#question").textContent = deleting ? "O cadastro de " + person.nome + " será excluído. Essa ação não pode ser desfeita." : "";
  $("fieldset").disabled = $("fieldset").hidden = deleting;
  $("#name").value = person?.nome ?? "";
  $("#age").value = person?.idade ?? "";
  $("#sex").value = person?.sexo ?? "";
  $("#confirm").textContent = deleting ? "Excluir" : person ? "Salvar alterações" : "Cadastrar";
  $("#confirm").classList.toggle("danger", deleting);
  dialog.showModal();
  $(deleting ? "#cancel" : "#name").focus();
}

$("#new").onclick = () => openForm("POST");
$("#cancel").onclick = $("#dismiss").onclick = () => { if (!busy) dialog.close(); };
dialog.oncancel = event => { if (busy) event.preventDefault(); };
form.onsubmit = event => {
  event.preventDefault();
  perform(async () => {
    const { method, person } = operation;
    const deleting = method === "DELETE";
    const body = deleting ? undefined : {
      id: person?.id, nome: $("#name").value.trim(), idade: $("#age").valueAsNumber, sexo: $("#sex").value
    };
    const call = await api(method, deleting ? "/Pessoa/" + person.id : "/Pessoa", body);
    inspect(call);
    dialog.close();
    $("#filter").value = "";
    // O GET de sincronização fica no histórico sem substituir a escrita no inspetor.
    const focusId = deleting ? undefined : person?.id ?? call.data.id;
    notify(deleting ? "Pessoa excluída." : person ? "Alterações salvas." : "Pessoa cadastrada.");
    await refresh(call, focusId);
  });
};

perform(() => refresh());
