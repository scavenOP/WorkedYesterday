import { Component, signal, HostListener, afterNextRender, inject, Injector } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe, PercentPipe } from '@angular/common';

interface Row {
  id: string;
  name: string;
  demo: boolean;
}
interface Change {
  id: number;
  name: string;
  at: string | null;
  undone: string | null;
  allowed: boolean;
  minutes: number;
}
interface Incident extends Row {
  version: number;
  screen: string;
  kind: string;
  closed: boolean;
  clock: string;
  confirmed: string | null;
  changes: Change[];
  checks: { at: string; works: boolean }[];
  plan: {
    status: string;
    ranking: { name: string; probability: number }[];
    next: number[];
    winner: number | null;
    waitUntil: string | null;
    gain: number;
  };
}
@Component({
  selector: 'app-root',
  imports: [FormsModule, DatePipe, PercentPipe],
  templateUrl: './app.html',
})
export class App {
  private injector = inject(Injector);
  private reportButton?: HTMLElement;
  private csrf = '';
  private sessionChannel = new BroadcastChannel('wy-session');
  private revision = 0;
  private reminderTimer?: number;
  private receivedAt = 0;
  reminder = signal<'off' | 'armed' | 'due'>('off');
  needsReload = signal(false);
  current = signal<Incident | null>(null);
  rows = signal<Row[]>([]);
  busy = signal(false);
  offline = signal(!navigator.onLine);
  note = signal('');
  panel = signal('');
  report = signal('');
  name = '';
  kind = 'Wi-Fi';
  intermittent = false;
  preset: { id: string; name: string } | null = null;
  custom = '';
  at = '';
  minutes = 1;
  reversible = false;
  slow = false;
  selected: number[] = [];
  constructor() {
    this.sessionChannel.onmessage = ({data}) => {
      if (data === 'erased' || data === this.current()?.id || !this.current()) {
        this.clearPrivateState();
        this.note.set('Cases changed in another tab. Reload to see the latest state.');
      }
    };
    void this.run('home');
  }
  private clearPrivateState() {
    this.cancelReminder();
    this.revision++;
    this.current.set(null);
    this.rows.set([]);
    this.panel.set('');
    this.report.set('');
    this.selected = [];
    this.name = this.custom = this.at = this.csrf = '';
    this.preset = null;
    this.intermittent = this.reversible = this.slow = false;
    this.needsReload.set(true);
  }
  @HostListener('window:offline') disconnected() {
    this.cancelReminder();
    this.offline.set(true);
  }
  cancelReminder() {
    window.clearTimeout(this.reminderTimer);
    this.reminder.set('off');
  }
  remind() {
    const t = this.current();
    if (!t?.plan.waitUntil || t.demo || t.closed || t.screen !== 'safe' || this.offline() || this.busy()) return;
    // Anchor the interval to server time even when the device clock is wrong.
    const interval = Date.parse(t.plan.waitUntil) - Date.parse(t.clock);
    if (!Number.isFinite(interval)) return;
    this.cancelReminder();
    this.reminder.set('armed');
    this.reminderTimer = window.setTimeout(() => {
      if (this.current() === t && !this.offline()) this.reminder.set('due');
    }, Math.max(0, interval - (performance.now() - this.receivedAt)));
  }
  ngOnDestroy() {
    this.cancelReminder();
    this.sessionChannel.close();
  }
  @HostListener('window:online') connected() {
    this.offline.set(false);
    void this.run(this.current() ? 'read' : 'home', {}, true);
  }
  get presets() {
    switch (this.current()?.kind) {
      case 'Wi-Fi':
        return [{id: 'upload', name: 'Backup upload started'}, {id: 'stream', name: 'Video stream started'}];
      case 'Printer':
        return [{id: 'queue', name: 'Print queue paused'}];
      default:
        return [];
    }
  }
  action(c: Change) {
    return c.name === 'Backup upload started'
      ? 'Pause the backup upload'
      : c.name === 'Video stream started'
        ? 'Pause the video stream'
        : 'Resume the print queue';
  }
  saveChange(unknownTime = false) {
    return this.run('change', {
      name: this.preset?.name ?? this.custom.trim(),
      preset: this.preset?.id,
      at: unknownTime ? null : this.changeTime(),
      minutes: this.minutes,
      reversible: !!this.preset && this.reversible,
      kind: this.slow ? 'slow' : '',
    });
  }
  timeline(t: Incident) {
    return [
      ...t.checks.map((c) => ({ at: c.at, label: c.works ? 'Works' : 'Broken', id: 0 })),
      ...t.changes.map((c) => ({ at: c.at, label: c.name, id: c.undone ? 0 : c.id })),
      ...t.changes
        .filter((c) => c.undone)
        .map((c) => ({ at: c.undone, label: 'Reversed · ' + c.name, id: 0 })),
    ].sort((a, b) => Date.parse(b.at || '1970') - Date.parse(a.at || '1970'));
  }
  showReport(t: Incident) {
    if (this.panel() !== 'report' && document.activeElement instanceof HTMLElement)
      this.reportButton = document.activeElement;
    this.report.set(
      [
        t.demo ? 'SIMULATED DEMO' : 'Household troubleshooting',
        t.name,
        t.plan.status,
        ...this.timeline(t)
          .reverse()
          .map((x) => (x.at ? new Date(x.at).toLocaleString() : 'Unknown time') + ' · ' + x.label),
        ...t.plan.ranking.map((r) => r.name + ' ' + (100 * r.probability).toFixed(1) + '%'),
        'Estimates only. The cause may be unrecorded.',
      ].join('\n'),
    );
    this.panel.set('report');
    afterNextRender(() => document.getElementById('report-preview')?.focus(), {injector:this.injector});
  }
  @HostListener('document:keydown.escape')
  closeReport() {
    if (this.panel() !== 'report') return;
    this.panel.set('');
    this.report.set('');
    this.reportButton?.focus();
    this.reportButton = undefined;
  }
  async copy() {
    try {
      await navigator.clipboard.writeText(this.report());
      this.note.set('Report copied.');
    } catch {
      this.note.set('Select the report text and copy it manually.');
    }
  }
  toggle(id: number) {
    this.selected = this.selected.includes(id)
      ? this.selected.filter((x) => x !== id)
      : [...this.selected, id];
  }
  async run(op: string, extra: object = {}, reconnect = false) {
    if (this.busy() || this.offline()) return;
    this.cancelReminder();
    this.busy.set(true);
    this.note.set('');
    const t = this.current();
    const revision = this.revision;
    try {
      const home = op === 'home';
      const request = () => fetch(home ? '/api/session' : '/api/case', {
        method: 'POST',
        cache: 'no-store',
        headers: { 'Content-Type': 'application/json', 'X-Journal': '1', 'X-WY-CSRF': this.csrf, 'ngsw-bypass': '1' },
        body: home
          ? undefined
          : JSON.stringify({
              op,
              id: t?.id ?? crypto.randomUUID(),
              version: t?.version ?? 0,
              ...extra,
            }),
      });
      let res: Response;
      if (reconnect && (home || op === 'read')) {
        // The online event can arrive before the network is ready. Never replay a case edit.
        const first = await request().catch((error) => {
          if (error instanceof TypeError) return null;
          throw error;
        });
        if (!first || first.status === 504) {
          await new Promise(resolve => setTimeout(resolve, 500));
          if (revision !== this.revision || this.offline()) return;
          res = await request();
        } else res = first;
      } else res = await request();
      if (revision !== this.revision) return;
      if (res.status === 504 && !navigator.onLine) {
        this.disconnected();
        return;
      }
      if ([401, 403, 404, 409].includes(res.status)) {
        this.clearPrivateState();
        this.note.set(res.status === 409
          ? 'The case changed or the entry was invalid. Reload before continuing.'
          : 'This case or session is no longer available. Reload your cases.');
        return;
      }
      if (!res.ok)
        throw Error(
          'Could not open this case. Return to the case list and retry.',
        );
      if (home) {
        const rows: Row[] = await res.json();
        if (revision !== this.revision) return;
        this.csrf = res.headers.get('X-WY-CSRF') ?? '';
        this.needsReload.set(false);
        this.name = '';
        this.intermittent = false;
        this.rows.set(rows);
        this.current.set(null);
      } else if (op === 'delete' || op === 'erase') {
        this.sessionChannel.postMessage(op === 'erase' ? 'erased' : t?.id);
        this.clearPrivateState();
        this.busy.set(false);
        await this.run('home');
        return;
      } else {
        const data: Incident = await res.json();
        if (revision !== this.revision) return;
        this.receivedAt = performance.now();
        if (data.screen === 'blocked' && op !== 'read') this.sessionChannel.postMessage(data.id);
        this.current.set(data);
        this.selected = [...data.plan.next];
      }
      this.panel.set('');
      this.report.set('');
      this.at = '';
      this.custom = '';
      this.reversible = false;
      this.slow = false;
      this.minutes = 1;
    } catch (e) {
      if (op === 'stop' || op === 'erase' || op === 'delete') {
        this.clearPrivateState();
        this.note.set(op === 'stop' ? 'Stop and contact a qualified professional. Could not save the stop.' : 'Deletion could not be confirmed. Reload to check.');
        return;
      }
      this.note.set(String(e));
    } finally {
      this.busy.set(false);
    }
  }
  date() {
    return this.at ? new Date(this.at).toISOString() : null;
  }
  changeTime() {
    return this.date() || new Date().toISOString();
  }
  remove(all = false) {
    if (
      confirm(all ? 'Erase every case from this device session?' : 'Delete this case permanently?')
    )
      void this.run(all ? 'erase' : 'delete');
  }
}
