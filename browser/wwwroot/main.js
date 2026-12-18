// The Step 0 screen. It is a thin client: it sends the commands and shows the readouts that docs/CONTRACT.md lists.
// Every sentence about the settlement comes from the simulation as a finished line. This file writes only labels.

const screen = document.querySelector('#screen');
const status = document.querySelector('#status');
const revision = new URL(import.meta.url).searchParams.get('v');
const LARGEST_SEED = 2147483647;

let sim;                 // the C# exports, once the runtime has loaded
let selectedScenario = '';
let choosing = false;
let seedText = '1';      // what the seed box holds on the start screen
let refusal = null;      // the last rejected command: { where, line }
let copied = false;
const unfolded = { people: false, record: false, why: {} };   // which fold-out panels are open

// ---------------------------------------------------------------- loading

function failed(error) {
    status.textContent = 'The simulation did not load. Reload to try again.';
    status.dataset.state = 'failed';
    screen.replaceChildren(el('section', { class: 'panel' },
        el('p', { class: 'refusal', text: 'The simulation did not load.' }),
        el('button', { class: 'primary', id: 'reload', text: 'Reload', onclick: () => location.reload() })));
    console.error(error);
}

try {
    const { dotnet } = await import('./_framework/dotnet.js?v=' + revision);
    // A missing file can leave the runtime waiting for ever, so give it half a minute.
    let timer;
    const timeout = new Promise((_, reject) => {
        timer = setTimeout(() => reject(new Error('The runtime took too long to load')), 30000);
    });
    const runtime = await Promise.race([dotnet.create(), timeout]).finally(() => clearTimeout(timer));
    const { Program } = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);
    sim = Program;
    const run = read('Run');
    document.querySelector('#versions').textContent = 'Rules ' + run.rulesVersion + ' · Data ' + run.dataVersion;
    status.textContent = 'The simulation is running in this page.';
    status.dataset.state = 'ready';
    render();
} catch (error) {
    failed(error);
}

// ---------------------------------------------------------------- talking to the simulation

function read(readout, ...args) {
    return JSON.parse(sim[readout](...args));
}

// Sends a command. A rejection is kept, with the simulation's own line, to show beside what was tapped.
function send(where, command, ...args) {
    const result = JSON.parse(sim[command](...args));
    refusal = result.accepted ? null : { where, line: result.line };
    copied = false;
    render();
    return result.accepted;
}

// ---------------------------------------------------------------- building the page

function el(tag, props = {}, ...children) {
    const node = document.createElement(tag);
    for (const [name, value] of Object.entries(props)) {
        if (value === undefined || value === null || value === false) continue;
        if (name === 'text') node.textContent = value;
        else if (name === 'class') node.className = value;
        else if (name.startsWith('on')) node.addEventListener(name.slice(2), value);
        else node.setAttribute(name, value === true ? '' : value);
    }
    for (const child of children.flat()) {
        if (child !== null && child !== undefined && child !== false) node.append(child);
    }
    return node;
}

function refusalFor(where) {
    return refusal && refusal.where === where ? el('p', { class: 'refusal', role: 'alert', text: refusal.line }) : null;
}

function render() {
    // Keep the keyboard where it was: every control carries a key, and the same control is found again afterwards.
    const key = document.activeElement && document.activeElement.dataset ? document.activeElement.dataset.key : null;
    const run = read('Run');
    document.body.dataset.phase = run.phase;
    if (!run.started || choosing) {
        screen.replaceChildren(...startScreen());
    } else {
        const view = {
            run,
            settlement: read('Settlement'),
            households: read('Households'),
            residents: read('Residents'),
            forecast: read('Forecast'),
            report: read('WinterReport'),
            agenda: read('Agenda'),
            vote: read('VoteResult'),
            leadership: read('Leadership'),
            succession: read('Succession'),
            ledger: read('Ledger'),
            chronicle: read('Chronicle'),
            record: read('RunRecord'),
        };
        view.person = id => view.residents.find(resident => resident.id === id);
        view.home = id => view.households.find(household => household.id === id);
        screen.replaceChildren(...runScreen(view).filter(node => node != null));
    }
    if (key) {
        const same = screen.querySelector('[data-key="' + key + '"]');
        if (same) same.focus({ preventScroll: true });
    }
}

// ---------------------------------------------------------------- the start screen

function startScreen() {
    const scenarios = read('Scenarios');
    const scenario = scenarios.find(one => one.id === selectedScenario) || scenarios[0];
    return [el('section', { class: 'panel start' },
        el('h2', { text: 'Choose a winter' }),
        el('div', { class: 'winter-list', role: 'group', 'aria-label': 'Starting winter' },
            scenarios.map(one => el('button', {
                type: 'button', class: 'choice', 'data-scenario': one.id, 'data-key': 'start-' + one.id,
                'aria-pressed': String(scenario.id === one.id), text: one.title,
                onclick: () => { selectedScenario = one.id; refusal = null; render(); },
            }))),
        el('p', { class: 'eyebrow', text: 'Year ' + scenario.year }),
        el('h2', { text: scenario.title }),
        el('p', { class: 'lead', text: scenario.intro }),
        el('form', { class: 'begin', onsubmit: event => { event.preventDefault(); begin(scenario.id); } },
            el('label', { for: 'seed', text: 'Seed' }),
            el('input', {
                id: 'seed', 'data-key': 'seed', inputmode: 'numeric', autocomplete: 'off', value: seedText,
                oninput: event => { seedText = event.target.value; },
            }),
            el('button', { class: 'primary', id: 'begin', 'data-key': 'begin', type: 'submit', text: 'Begin the Sealing' })),
        el('p', { class: 'hint', text: 'The seed fixes the winter\'s luck. The same seed and the same choices always give the same winter.' }),
        refusalFor('start'))];
}

function begin(scenario, seed = seedText.trim()) {
    if (!/^\d{1,10}$/.test(seed) || Number(seed) > LARGEST_SEED) {
        refusal = { where: 'start', line: 'The seed must be a whole number from 0 to ' + LARGEST_SEED + '.' };
        render();
        return;
    }
    choosing = false;
    seedText = String(Number(seed));
    // A new run opens with every Why panel folded. The folds are cleared first, because sending draws the page.
    const folds = unfolded.why;
    unfolded.why = {};
    if (send('start', 'StartRun', scenario, Number(seed))) window.scrollTo(0, 0);
    else unfolded.why = folds;
}

// ---------------------------------------------------------------- a run

function runScreen(view) {
    const { run } = view;
    const parts = [
        el('section', { class: 'where' },
            el('ol', { class: 'steps', 'aria-label': 'The year so far' },
                step('The Sealing', run.phase === 'sealing', run.phase !== 'sealing'),
                step('Winter', run.phase === 'winter', run.phase === 'reckoning' || run.phase === 'turn-of-year'),
                step('The Reckoning', run.phase === 'reckoning', run.phase === 'turn-of-year')),
            el('p', { class: 'eyebrow', text: 'Year ' + run.year + ' · ' + run.phaseName }),
            el('h2', { text: run.title }),
            run.phase === 'sealing' ? el('p', { class: 'lead', text: run.intro }) : null),
    ];
    if (run.phase === 'sealing') parts.push(...sealing(view));
    else if (run.phase === 'winter') parts.push(...sealed(view));
    else if (run.phase === 'reckoning') parts.push(...reckoning(view));
    else parts.push(...yearEnd(view));
    parts.push(people(view), record(view));
    return parts;
}

function step(name, current, done) {
    return el('li', { class: current ? 'current' : done ? 'done' : '', 'aria-current': current ? 'step' : null, text: name });
}

// ---------------------------------------------------------------- the Sealing

function sealing(view) {
    const { settlement, forecast } = view;
    return [
        challengePanel(view, false),
        carriedPanel(view),
        heatPanel(view),
        duePanel(view),
        el('section', { class: 'households' }, view.households.map(household => householdCard(view, household, true))),
        el('section', { class: 'panel furnace' },
            el('h3', { text: 'The Furnace' }),
            el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Furnace engineer' }), view.person(settlement.furnaceEngineer).name),
            el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Apprentice' }),
                settlement.apprentice ? view.person(settlement.apprentice).name : 'Nobody'),
            el('div', { class: 'choices', role: 'group', 'aria-label': 'Who trains under the Furnace engineer' },
                apprenticeButton(settlement, 'none', 'Nobody'),
                settlement.apprenticeCandidates.map(id => apprenticeButton(settlement, id, view.person(id).name + ', ' + view.person(id).age))),
            refusalFor('apprentice'),
            warnings(forecast.warnings)),
        el('section', { class: 'panel act' },
            el('h3', { text: 'Who will comply' }),
            el('p', { class: 'line', id: 'compliance-line', text: forecast.complianceLine }),
            forecast.compliance.length
                ? el('p', { class: 'hint', text: 'Each household above shows how its people will answer. Nobody refuses the winter\'s work. The apprentice place can be refused.' })
                : null,
            refusalFor('seal'),
            el('button', { class: 'primary', id: 'seal', 'data-key': 'seal', text: 'Seal the doors', onclick: () => {
                if (send('seal', 'SealDoors')) window.scrollTo(0, 0);
            } })),
    ];
}

// The promises of heat this winter's Sealing settles: what the draft does to each, and what that is worth.
function duePanel(view) {
    const { forecast } = view;
    if (!forecast.promises.length) return null;
    const moved = effect => view.person(effect.resident).name + ' ' + (effect.amount < 0 ? '−' : '+') + Math.abs(effect.amount);
    return el('section', { class: 'panel due', 'data-panel': 'due' },
        el('h3', { text: 'Promises that come due' }),
        el('p', { class: 'line', 'data-promises-line': '', text: forecast.promisesLine }),
        el('ul', { class: 'promises' }, forecast.promises.map(promise => el('li', { 'data-due': promise.promise, 'data-outcome': promise.outcome },
            el('p', { class: 'line verdict', text: promise.promiseLine }),
            el('p', { class: 'line outcome-' + promise.outcome, 'data-due-line': promise.promise, text: promise.line }),
            promise.effects.length
                ? el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Loyalty' }), promise.effects.map(moved).join(', '))
                : null,
            el('p', { class: 'hint', text: promise.stakeLine })))));
}

function heatPanel(view) {
    const { settlement, forecast } = view;
    const pips = [];
    for (let at = 0; at < settlement.heatBudget; at++) pips.push(el('i', { class: at < settlement.heatUsed ? 'spent' : '' }));
    return el('section', { class: 'panel heat' },
        el('h3', { text: 'Heat' }),
        el('div', { class: 'pips', 'aria-hidden': 'true' }, pips),
        el('p', { class: 'line', id: 'heat-line', text: settlement.heatLine }),
        el('p', { class: 'line', text: settlement.warmLine }),
        el('p', { class: 'line shortage', text: forecast.shortageLine }));
}

function apprenticeButton(settlement, id, name) {
    const chosen = (settlement.apprentice || 'none') === id;
    return el('button', {
        class: 'choice', 'data-apprentice': id, 'data-key': 'apprentice-' + id, 'aria-pressed': String(chosen), text: name,
        onclick: () => send('apprentice', 'AssignApprentice', id),
    });
}

function householdCard(view, household, open) {
    const { settlement } = view;
    const forecast = view.forecast.households.find(one => one.household === household.id);
    return el('article', { class: 'household outcome-' + forecast.outcome, 'data-household-card': household.id },
        el('header', {},
            el('h3', { text: household.name }),
            el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Last winter' }), el('span', { class: 'level-name', text: household.lastWinterName }))),
        open
            ? el('div', { class: 'levels', role: 'group', 'aria-label': 'Heat for ' + household.name },
                settlement.levels.map(option => el('button', {
                    class: 'level', 'data-household': household.id, 'data-level': option.level,
                    'data-key': household.id + '-' + option.level, 'aria-pressed': String(household.level === option.level),
                    onclick: () => send(household.id, 'SetHeat', household.id, option.level),
                }, el('b', { text: option.name }), el('small', { text: option.cost + (option.cost === 1 ? ' measure' : ' measures') }))))
            : el('p', { class: 'fact fixed' }, el('span', { class: 'key', text: 'This winter' }), el('b', { class: 'badge level-' + household.level, text: household.levelName })),
        refusalFor(household.id),
        el('p', { class: 'line outlook', text: forecast.line }),
        el('ul', { class: 'members' }, household.members.map(id => member(view, view.person(id), forecast))),
        warnings(forecast.warnings));
}

function member(view, person, forecast) {
    const risk = forecast.members.find(one => one.resident === person.id);
    const apprentice = view.settlement.apprentice === person.id;
    return el('li', {},
        el('span', { class: 'who' },
            el('b', { text: person.name }), ', ' + person.age,
            person.postName && person.post !== 'apprentice' ? el('em', { class: 'tag', text: person.postName }) : null,
            apprentice ? el('em', { class: 'tag', text: 'Apprentice' }) : null,
            person.frail ? el('em', { class: 'tag frail', text: 'Frail' }) : null),
        person.ambition ? el('p', { class: 'wish', text: person.ambition.line }) : null,
        risk ? el('span', { class: 'risk' + (risk.risk === 0 ? ' none' : '') },
            el('span', { class: 'meter', 'aria-hidden': 'true' }, el('i', { style: 'width:' + risk.risk + '%' })),
            el('b', { text: risk.risk === 0 ? 'No risk' : 'Risk ' + risk.risk + ' in 100' }),
            risk.causes.length ? el('small', { text: risk.causes.map(cause => cause.name + ' ' + cause.points).join(' · ') }) : null) : null,
        comply(view.forecast.compliance.find(one => one.resident === person.id)));
}

// How one resident will answer what the Sealing asks: the simulation's answer and line, then its reason and
// the heat that would change it. A child and the Keeper are asked nothing, so they have none.
function comply(answer) {
    if (!answer) return null;
    const why = answer.answer === 'gladly' ? answer.reasonLine : answer.reasonLine + ' ' + answer.demandLine;
    return el('span', { class: 'comply answer-' + answer.answer, 'data-comply': answer.resident, 'data-answer': answer.answer },
        el('b', { text: answer.answerName }),
        el('span', { text: answer.line }),
        el('small', { text: why }));
}

function warnings(list) {
    return list.length ? el('ul', { class: 'warnings' }, list.map(warning => el('li', { text: warning.line }))) : null;
}

// ---------------------------------------------------------------- the doors are sealed

function sealed(view) {
    return [
        el('section', { class: 'panel act' },
            el('p', { class: 'lead', text: 'The doors are sealed. The allocation below is fixed, and this is the forecast as it stood when they closed.' }),
            refusalFor('winter'),
            el('button', { class: 'primary', id: 'winter', 'data-key': 'winter', text: 'Let the winter pass', onclick: () => {
                if (send('winter', 'ResolveWinter')) window.scrollTo(0, 0);
            } })),
        heatPanel(view),
        duePanel(view),
        el('section', { class: 'households' }, view.households.map(household => householdCard(view, household, false))),
        furnaceFacts(view),
    ];
}

function furnaceFacts(view) {
    const { settlement, forecast } = view;
    return el('section', { class: 'panel furnace' },
        el('h3', { text: 'The Furnace' }),
        el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Furnace engineer' }), view.person(settlement.furnaceEngineer).name),
        el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Apprentice' }), settlement.apprentice ? view.person(settlement.apprentice).name : 'Nobody'),
        warnings(forecast.warnings));
}

// ---------------------------------------------------------------- after the winter

// The winter report comes first, because the Reckoning answers for it. Then the agenda, the ledger and the close.
function reckoning(view) {
    const { agenda } = view;
    return [
        ...winterReport(view, agenda.items.length || view.vote || view.leadership ? el('a', { class: 'jump', href: '#reckoning', text: 'Go to the Reckoning' }) : null),
        loyalty(view, 'Loyalty after the winter'),
        el('section', { class: 'panel meeting', id: 'reckoning' },
            el('h3', { text: 'The Reckoning of year ' + agenda.year }),
            el('p', { class: 'lead', id: 'agenda-line', text: agenda.line }),
            agenda.notices.map(line => el('p', { class: 'line good', text: line })),
            agenda.items.length
                ? el('p', { class: 'hint', text: 'Every item needs an answer, and an answer is final. Grant it and the next Sealing is held to it. Promise it and it goes into the ledger, to be judged when it comes due. Refuse it and the Keeper loses loyalty with everyone behind it.' })
                : null),
        ...agendaCards(view, true),
        admissionPanel(view, true),
        challengePanel(view, true),
        ledgerPanel(view),
        el('section', { class: 'panel act' },
            view.leadership && !view.leadership.held
                ? el('p', { class: 'line', id: 'close-warning', text: 'Closing the Reckoning holds the leadership vote. Nothing can be answered or matched after it.' })
                : null,
            // A match that counts for nothing is said once more here, where the vote is about to be held.
            view.leadership && !view.leadership.held
                ? view.leadership.offers.filter(offer => offer.match && offer.clashLine).slice(0, 1)
                    .map(offer => el('p', { class: 'line caution', id: 'close-clash', text: offer.clashLine }))
                : null,
            refusalFor('close'),
            el('button', { class: 'primary', id: 'close', 'data-key': 'close', text: 'Close the Reckoning', onclick: () => {
                if (send('close', 'CloseReckoning')) window.scrollTo(0, 0);
            } })),
        replayPanel(view),
        ...whatWasSealed(view),
    ];
}

// The Turn of the year: what the Reckoning decided and what it did to loyalty, then the winter behind it.
function yearEnd(view) {
    const { agenda, run } = view;
    const changed = view.succession && view.succession.year === run.year;
    return [
        challengePanel(view, false),
        changed ? successionPanel(view) : null,
        chroniclePanel(view),
        el('section', { class: 'panel meeting', id: 'reckoning' },
            el('h3', { text: 'The Reckoning of year ' + agenda.year }),
            el('p', { class: 'lead', id: 'agenda-line', text: agenda.line })),
        ...agendaCards(view, false),
        admissionPanel(view, false),
        ledgerPanel(view),
        loyalty(view, changed ? 'Loyalty to the new Keeper' : 'Loyalty after the Reckoning'),
        el('section', { class: 'panel act' },
            el('p', { class: 'line', text: 'The Turn of the year, and the years after it, are not built yet. This run ends here.' }),
            changed && run.scenario === 'election-challenge' ? el('div', { class: 'again' },
                el('p', { class: 'line', text: 'The next winter can be played as the new Keeper. It opens on the same Hall one year on, with the two mandate promises due. It does not carry over what you chose this year.' }),
                el('button', { class: 'primary', id: 'successor', 'data-key': 'successor', text: 'Play the next winter as ' + view.person(view.succession.newKeeper).name,
                    onclick: () => begin('election-successor', String(run.seed)) })) : null,
            el('div', { class: 'again' },
                el('button', { class: 'primary', id: 'again', 'data-key': 'again', text: 'Same winter, choose again', onclick: () => begin(run.scenario, String(run.seed)) }),
                el('button', { class: 'choice', id: 'choose-winter', text: 'Choose a scenario', onclick: () => {
                    choosing = true; refusal = null; render(); window.scrollTo(0, 0);
                } }),
                el('button', { class: 'choice', id: 'new-winter', 'data-key': 'new-winter', text: 'A different winter', onclick: () => begin(run.scenario, String(Math.floor(Math.random() * 1000000))) })),
            el('p', { class: 'hint', text: 'Same winter keeps seed ' + run.seed + ', so the luck is the same and only your choices change.' })),
        replayPanel(view),
        el('h3', { class: 'divider', text: 'The winter behind it' }),
        ...winterReport(view, null),
        ...whatWasSealed(view),
    ];
}

function winterReport(view, jump) {
    const { report } = view;
    return [
        el('section', { class: 'panel report' },
            el('h3', { text: 'The winter of year ' + report.year }),
            el('p', { class: 'lead', id: 'report-line', text: report.line }),
            report.unharmed.length && report.harms.length
                ? el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Unharmed' }), report.unharmed.map(id => view.person(id).name).join(', '))
                : null,
            jump),
        el('section', { class: 'harms' }, report.harms.map(harm => harmCard(view, harm))),
    ];
}

function replayPanel(view) {
    const replay = read('Replay', view.record.text);
    return el('section', { class: 'panel replay', id: 'replay', 'data-matches': String(replay.accepted && replay.matches) },
        el('h3', { text: 'Replay check' }),
        el('p', { class: 'line ' + (replay.accepted && replay.matches ? 'good' : 'refusal'), text: replay.line }),
        el('ul', { class: 'checks' }, replay.phases.map(phase => el('li', { class: phase.matches ? 'same' : 'differs' },
            el('b', { text: 'After year ' + phase.year + ', ' + phase.phaseName }),
            el('span', {}, el('span', { class: 'key', text: 'This run' }), el('code', { text: phase.recorded || 'none' })),
            el('span', {}, el('span', { class: 'key', text: 'The replay' }), el('code', { text: phase.replayed || 'none' }))))));
}

function whatWasSealed(view) {
    return [
        el('h3', { class: 'divider', text: 'What you sealed, and what the forecast said' }),
        heatPanel(view),
        duePanel(view),
        el('section', { class: 'households' }, view.households.map(household => householdCard(view, household, false))),
        furnaceFacts(view),
    ];
}

// ---------------------------------------------------------------- the Chronicle

// The year as the simulation wrote it down, entry by entry, each with the people involved. A name opens that
// person's loyalty further down the page. The Keeper has no loyalty to open, so the Keeper's name is plain.
function chroniclePanel(view) {
    const { chronicle } = view;
    return el('section', { class: 'panel chronicle', id: 'chronicle' },
        el('h3', { text: 'The Chronicle' }),
        chronicle.years.length ? null : el('p', { class: 'line', text: chronicle.line }),
        chronicle.years.flatMap(year => [
            el('p', { class: 'eyebrow', text: year.line }),
            el('ol', { class: 'entries' }, year.entries.map((entry, at) => el('li', { 'data-entry': entry.kind },
                el('p', { class: 'line', text: entry.line }),
                entry.people.length ? el('p', { class: 'tags' }, entry.people.map(id => personLink(view, id, year.year + '-' + at))) : null))),
        ]));
}

function personLink(view, id, where) {
    const person = view.person(id);
    if (person.loyalty === null) return el('em', { class: 'tag', text: person.name });
    return el('button', {
        class: 'tag person', 'data-person': id, 'data-key': 'entry-' + where + '-' + id, text: person.name,
        onclick: () => {
            unfolded.why[id] = true;
            render();
            const fold = document.querySelector('[data-why="' + id + '"]');
            if (fold) fold.scrollIntoView({ block: 'start' });
        },
    });
}

// ---------------------------------------------------------------- the agenda and the ledger

const ANSWERS = [['grant', 'Grant'], ['promise', 'Promise'], ['refuse', 'Refuse']];

function agendaCards(view, open) {
    const { agenda } = view;
    const cards = [];
    if (agenda.items.length) cards.push(el('section', { class: 'items' }, agenda.items.map(item => itemCard(view, item, open))));
    if (agenda.withoutSlot.length) {
        cards.push(el('h3', { class: 'divider', text: 'Demands that found no slot' }),
            el('section', { class: 'items' }, agenda.withoutSlot.map(item => itemCard(view, item, false))));
    }
    return cards;
}

// One demand: who speaks and what they ask, why it has its slot, who stands behind it and the harm it answers for.
function itemCard(view, item, open) {
    const speaker = view.person(item.speaker);
    return el('article', { class: 'item answer-' + (item.answer || 'none'), 'data-item-card': item.id, 'data-answered': item.answer || null },
        el('header', {},
            el('p', { class: 'eyebrow', text: item.slot ? 'Slot ' + item.slot + ' of ' + view.agenda.slots : 'No slot' }),
            el('h3', { text: speaker.name }),
            el('p', { class: 'fact', text: speaker.age + ' · ' + view.home(speaker.household).name })),
        item.kind === 'ambition' ? el('p', { class: 'eyebrow', text: 'Ambition' }) : null,
        el('p', { class: 'lead', text: item.line }),
        el('h4', { text: item.slot ? 'Why it is heard' : 'Why it is not heard' }),
        el('p', { class: 'line', text: item.slotLine }),
        item.backers.length || item.kind !== 'ambition' ? el('h4', { text: 'Who stands behind it' }) : null,
        item.backers.length
            ? el('ul', { class: 'links' }, item.backers.map(backer => el('li', { text: backer.line })))
            : item.kind === 'ambition' ? null : el('p', { class: 'line quiet', text: 'The speaker alone.' }),
        item.harms.length ? el('h4', { text: 'The harm behind it' }) : null,
        item.harms.length ? el('ul', { class: 'links' }, item.harms.map(harm => el('li', { text: harm.line + ' ' + harm.avoidabilityLine }))) : null,
        item.answer ? el('h4', { text: 'The Keeper\'s answer' }) : null,
        item.answer ? el('p', { class: 'line verdict', 'data-answer-line': item.answer, text: item.answerLine }) : null,
        open && !item.answer
            ? el('div', { class: 'answers', role: 'group', 'aria-label': 'Answer ' + speaker.name },
                ANSWERS.map(([answer, name]) => el('button', {
                    class: 'choice', 'data-item': item.id, 'data-answer': answer, 'data-key': item.id + '-' + answer, text: name,
                    onclick: () => send('item-' + item.id, 'AnswerItem', item.id, answer),
                })))
            : null,
        refusalFor('item-' + item.id));
}

function admissionPanel(view, open) {
    const vote = view.vote;
    if (!vote || (!open && !vote.held)) return null;
    const promised = view.ledger.promises.some(p => p.kind === 'call-vote');
    const action = (id, label, command, ...args) => el('button', {
        id, class: 'choice', 'data-key': id, text: label,
        onclick: () => {
            if (send('admission', command, ...args)) {
                const panel = document.querySelector('#admission');
                panel.focus({ preventScroll: true });
                panel.scrollIntoView({ block: 'nearest' });
            }
        },
    });
    return el('section', { class: 'panel admission', id: 'admission', tabindex: '-1' },
        el('p', { class: 'eyebrow', text: vote.slot ? 'Slot ' + vote.slot + ' of ' + view.agenda.slots : 'Optional proposal' }),
        el('h3', { text: 'A request from outside' }),
        el('p', { class: 'line', text: vote.line }),
        vote.held ? el('p', { class: 'lead', id: 'vote-result', text: vote.result }) : null,
        vote.held ? el('details', { class: 'ballots' },
            el('summary', { text: 'How everyone voted' }),
            el('ul', { class: 'links' }, vote.ballots.map(b => el('li', { 'data-ballot': b.resident, class: b.isKeeper ? 'keeper-vote' : '', text: b.line })))) : null,
        open && !vote.held && !vote.slot ? el('div', { class: 'choices' },
            action('table', 'Table the proposal', 'TableProposal', 'admission', vote.request),
            !promised ? action('pledge', 'Promise a vote by next year', 'MakePromise', vote.sponsor, 'call-vote', vote.request) : null) : null,
        open && !vote.held && vote.slot ? el('div', { class: 'keeper-ballot' },
            el('h4', { text: 'Your vote as Keeper' }),
            el('p', { class: 'line', text: 'Cast your vote to call the count. You have one vote. A tie turns the family away.' }),
            view.agenda.items.some(i => i.demand === 'heat')
                ? el('p', { class: 'hint', text: 'Households weigh heat grants and promises they trust. Only answers given before the vote count.' }) : null,
            el('div', { class: 'choices', role: 'group', 'aria-label': 'Cast your admission vote' },
                action('vote-yes', 'Vote yes', 'CallVote', vote.request, 'yes'),
                action('vote-no', 'Vote no', 'CallVote', vote.request, 'no'))) : null,
        refusalFor('admission'));
}

// A challenge for the office of Keeper. Before the vote it shows who stands and what they offer, and at the
// Reckoning each offer can be matched. After the vote it shows the result and every ballot with its sum.
function challengePanel(view, open) {
    const vote = view.leadership;
    if (!vote) return null;
    const match = offer => el('button', {
        class: 'choice', 'data-match': offer.id, 'data-key': 'match-' + offer.id, text: 'Match this offer',
        onclick: () => {
            if (send('challenge', 'MakePromise', offer.household, 'match-offer', offer.id)) {
                const panel = document.querySelector('#challenge');
                panel.focus({ preventScroll: true });
                panel.scrollIntoView({ block: 'nearest' });
            }
        },
    });
    return el('section', { class: 'panel challenge', id: 'challenge', tabindex: '-1', 'data-held': String(vote.held), 'data-stays': String(vote.keeperStays) },
        el('p', { class: 'eyebrow', text: vote.held ? 'The leadership vote' : 'A leadership vote this year' }),
        el('h3', { text: view.person(vote.challenger).name + ' stands for Keeper' }),
        vote.held ? el('p', { class: 'lead', id: 'leader-result', text: vote.result }) : el('p', { class: 'line', id: 'challenge-line', text: vote.line }),
        vote.held ? null : el('p', { class: 'line', text: vote.tenureLine }),
        el('h4', { text: vote.held ? 'What was offered' : 'What ' + view.person(vote.challenger).name + ' offers' }),
        el('ul', { class: 'offers' }, vote.offers.map(offer => el('li', { 'data-offer': offer.id, 'data-matched': offer.match || null },
            el('p', { class: 'line verdict', text: offer.line }),
            offer.matchLine ? el('p', { class: 'line good', 'data-match-line': offer.id, text: offer.matchLine }) : null,
            offer.clashLine ? el('p', { class: 'line caution', 'data-clash-line': offer.id, text: offer.clashLine }) : null,
            open && offer.canMatch ? match(offer) : null))),
        open && vote.offers.some(offer => offer.canMatch)
            ? el('p', { class: 'hint', text: 'A match is your own promise of the same heat, written into the ledger. The household weighs it by how far it believes your word, and it counts for nothing if it cannot be kept beside everything else you grant and promise for that winter.' })
            : null,
        refusalFor('challenge'),
        vote.held ? null : el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Voters' }), vote.voters.map(id => view.person(id).name).join(', ')),
        el('p', { class: 'line quiet', text: vote.scoreLine }),
        vote.held ? el('details', { class: 'ballots', open: true },
            el('summary', { text: 'How everyone voted, and why' }),
            el('ul', { class: 'links' }, vote.ballots.map(ballot => el('li', {
                'data-leader-ballot': ballot.resident, 'data-for': ballot.forChallenger ? 'challenger' : 'keeper',
                class: ballot.role === 'voter' ? '' : 'keeper-vote', text: ballot.line,
            })))) : null);
}

// The office has changed hands: who took it, the promises they won it on and the promises that came with it.
function successionPanel(view) {
    const { succession } = view;
    const listed = promises => promises.length
        ? el('ul', { class: 'links' }, promises.map(promise => el('li', { 'data-promise-line': promise.id, text: promise.line })))
        : null;
    return el('section', { class: 'panel succession', id: 'succession' },
        el('p', { class: 'eyebrow', text: 'A new Keeper' }),
        el('h3', { text: view.person(succession.newKeeper).name + ' is Keeper' }),
        el('p', { class: 'lead', id: 'succession-line', text: succession.line }),
        el('h4', { text: 'The mandate' }),
        el('p', { class: 'line', text: succession.mandateLine }),
        listed(succession.mandate),
        el('h4', { text: 'What came with the office' }),
        el('p', { class: 'line', text: succession.movedLine }),
        listed(succession.moved),
        succession.shortfallLine ? el('p', { class: 'line caution', id: 'succession-shortfall', text: succession.shortfallLine }) : null);
}

function ledgerPanel(view) {
    const { ledger } = view;
    return el('section', { class: 'panel ledger', id: 'ledger' },
        el('h3', { text: 'The promise ledger' }),
        el('p', { class: 'line', id: 'ledger-line', text: ledger.line }),
        ledger.due.length ? el('p', { class: 'line', id: 'due-line', text: ledger.dueLine }) : null,
        ledger.promises.length ? el('ul', { class: 'promises' }, ledger.promises.map(promise => el('li', { 'data-promise': promise.id },
            el('p', { class: 'line verdict', text: promise.line }),
            el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Made to' }), promise.beneficiaries.map(id => view.person(id).name).join(', ')),
            el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Witnessed by' }), promise.witnesses.map(id => view.person(id).name).join(', ')),
            el('p', { class: 'tags' },
                el('em', { class: 'tag', text: promise.stateName }),
                el('em', { class: 'tag', text: promise.yearSettled ? 'Settled in year ' + promise.yearSettled : 'Due in year ' + promise.yearDue }),
                el('em', { class: 'tag', text: promise.bindsName }))))) : null);
}

function harmCard(view, harm) {
    const person = view.person(harm.resident);
    return el('article', { class: 'harm avoid-' + harm.avoidability, 'data-harm': harm.resident },
        el('header', {},
            el('h3', { text: person.name }),
            el('p', { class: 'fact', text: person.age + ' · ' + view.home(person.household).name })),
        el('p', { class: 'lead', text: harm.line }),
        el('h4', { text: 'Why it happened' }),
        el('table', { class: 'causes' },
            el('tbody', {},
                harm.causes.map(cause => el('tr', {}, el('td', { text: cause.name }), el('td', { text: '+' + cause.points }))),
                el('tr', { class: 'sum' }, el('td', { text: 'Risk' }), el('td', { text: harm.risk + ' in 100' })),
                el('tr', {}, el('td', { text: 'The draw' }), el('td', { text: String(harm.draw) })))),
        el('p', { class: 'line', text: harm.riskLine }),
        el('h4', { text: 'Your decisions behind it' }),
        harm.decisionLinks.length
            ? el('ul', { class: 'links' }, harm.decisionLinks.map(link => el('li', { text: link.line })))
            : el('p', { class: 'line quiet', text: 'None.' }),
        el('h4', { text: 'Could it have been avoided?' }),
        el('p', { class: 'line verdict', 'data-avoidability': harm.avoidability, text: harm.avoidabilityLine }),
        harm.warnings.length ? el('h4', { text: 'What the forecast warned' }) : null,
        warnings(harm.warnings));
}

// ---------------------------------------------------------------- loyalty, and why

// One fold for each resident who has a loyalty to the Keeper. Inside is the simulation's own sum: every part
// with its amount, and the total they add up to.
function loyalty(view, title) {
    return el('section', { class: 'panel loyalty', id: 'loyalty' },
        el('h3', { text: title }),
        el('p', { class: 'hint', text: 'Open anyone to read why their loyalty to the Keeper stands where it does.' }),
        view.residents.filter(person => person.loyalty !== null).map(person => whyFold(view, person)));
}

// At the Sealing, before anything has happened this year: whoever came into it carrying a memory of an earlier
// winter, with the same sum the Reckoning shows. Nothing is shown when nobody carries one.
function carriedPanel(view) {
    const carriers = view.residents.filter(person => person.loyalty !== null && read('Memories', person.id).length > 0);
    if (!carriers.length) return null;
    return el('section', { class: 'panel loyalty', id: 'loyalty' },
        el('h3', { text: 'What the Hall remembers' }),
        el('p', { class: 'hint', text: 'These residents carry a memory of an earlier winter. Open one to read what it costs you, and why.' }),
        carriers.map(person => whyFold(view, person)));
}

function whyFold(view, person) {
    const why = read('Why', person.id);
    const memories = read('Memories', person.id);
    const moved = why.moved === 0 ? 'No change' : (why.moved < 0 ? 'Down ' : 'Up ') + Math.abs(why.moved);
    return el('details', {
        class: 'why move-' + (why.moved < 0 ? 'down' : why.moved > 0 ? 'up' : 'level'), 'data-why': person.id,
        open: unfolded.why[person.id], ontoggle: event => { unfolded.why[person.id] = event.target.open; },
    },
        el('summary', { 'data-key': 'why-' + person.id },
            el('b', { text: person.name }),
            el('span', { class: 'total', text: why.total + ' of 100' }),
            el('span', { class: 'moved', text: moved })),
        el('p', { class: 'line', text: why.line }),
        el('table', { class: 'causes sums' },
            el('tbody', {},
                why.contributions.map(part => el('tr', { 'data-source': part.source },
                    el('td', {},
                        el('b', { text: part.sourceName }),
                        el('span', { text: part.line }),
                        memoryFacts(view, memories.find(memory => memory.id === part.memory))),
                    el('td', { 'data-amount': String(part.amount), text: signed(part) }))),
                el('tr', { class: 'sum' },
                    el('td', { text: 'Loyalty now' }),
                    el('td', { 'data-total': String(why.total), text: String(why.total) })))));
}

// Where the resident stood is a plain number. Everything since is shown as what it added or took away.
function signed(part) {
    if (part.source === 'standing' || part.amount === 0) return String(part.amount);
    return (part.amount < 0 ? '−' : '+') + Math.abs(part.amount);
}

function memoryFacts(view, memory) {
    if (!memory) return null;
    const facts = ['Strength ' + memory.strength + ' of 100'];
    if (memory.landing === 'policy') facts.push('Held against the policy, not a person');
    else if (memory.about) facts.push('Held against ' + view.person(memory.about).name + (memory.landing === 'descendants' ? ' and descendants' : ''));
    else facts.push('Held against nobody');
    if (memory.secondhand) facts.push('Secondhand');
    if (memory.madeRight) facts.push('Made right');
    return el('small', { text: facts.join(' · ') });
}

// ---------------------------------------------------------------- the people and the record

function people(view) {
    return el('details', { class: 'panel people', open: unfolded.people, ontoggle: event => { unfolded.people = event.target.open; } },
        el('summary', { 'data-key': 'people', text: 'The people (' + view.residents.length + ')' }),
        el('ul', {}, view.residents.map(person => el('li', {},
            el('p', {}, el('b', { text: person.name }), ', ' + person.age + ' · ' + view.home(person.household).name,
                person.postName ? el('em', { class: 'tag', text: person.postName }) : null,
                person.frail ? el('em', { class: 'tag frail', text: 'Frail' }) : null),
            el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Traits' }), person.traits.join(', ')),
            el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Values' }), person.valueNames.length ? person.valueNames.join(', ') : 'None yet'),
            person.loyalty === null ? null
                : el('p', { class: 'fact' }, el('span', { class: 'key', text: 'Loyalty to the Keeper' }), person.loyalty + ' of 100')))));
}

function record(view) {
    return el('details', { class: 'panel record', open: unfolded.record, ontoggle: event => { unfolded.record = event.target.open; } },
        el('summary', { 'data-key': 'record-summary', text: 'Run record' }),
        el('p', { class: 'hint', text: 'Everything needed to replay this run exactly. Send it with a report and the same winter can be run again.' }),
        el('textarea', { id: 'record', 'data-key': 'record', readonly: true, rows: String(view.record.text.split('\n').length), spellcheck: 'false', text: view.record.text }),
        el('button', { class: 'choice', id: 'copy', 'data-key': 'copy', text: copied ? 'Copied' : 'Copy the record', onclick: async () => {
            const box = document.querySelector('#record');
            let worked = false;
            try {
                await navigator.clipboard.writeText(box.value);
                worked = true;
            } catch {
                box.select();
                try { worked = document.execCommand('copy'); } catch { worked = false; }
            }
            copied = worked;
            // When the browser refuses, the record stays selected so it can be copied by hand.
            if (!worked) box.select();
            document.querySelector('#copy').textContent = worked ? 'Copied' : 'Copy the record';
            document.querySelector('#copy-help').textContent = worked ? '' : 'The browser would not copy it. The record is selected, so copy it by hand.';
        } }),
        el('p', { class: 'refusal', id: 'copy-help', role: 'status' }));
}
