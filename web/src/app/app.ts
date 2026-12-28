import { Component, signal, HostListener } from '@angular/core';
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
  private csrf = '';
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
    void this.run('home');
  }
  @HostListener('window:offline') disconnected() {
    this.offline.set(true);
  }
  @HostListener('window:online') connected() {
    this.offline.set(false);
    void this.run(this.current() ? 'read' : 'home');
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
  async run(op: string, extra: object = {}) {
    if (this.busy() || this.offline()) return;
    this.busy.set(true);
    this.note.set('');
    const t = this.current();
    try {
      const home = op === 'home';
      const res = await fetch(home ? '/api/session' : '/api/case', {
        method: 'POST',
        cache: 'no-store',
        headers: { 'Content-Type': 'application/json', 'X-Journal': '1', 'X-WY-CSRF': this.csrf },
        body: home
          ? undefined
          : JSON.stringify({
              op,
              id: t?.id ?? crypto.randomUUID(),
              version: t?.version ?? 0,
              ...extra,
            }),
      });
      if (res.status === 504 && !navigator.onLine) {
        this.disconnected();
        return;
      }
      if (!res.ok)
        throw Error(
          res.status === 409
            ? 'This entry changed or was invalid. Reopen the case and check the time and details.'
            : 'Could not open this case. Return to the case list and retry.',
        );
      if (home) {
        this.csrf = res.headers.get('X-WY-CSRF') ?? '';
        this.rows.set(await res.json());
        this.current.set(null);
      } else if (op === 'delete' || op === 'erase') {
        this.busy.set(false);
        await this.run('home');
        return;
      } else {
        const data: Incident = await res.json();
        this.current.set(data);
        this.selected = [...data.plan.next];
      }
      this.panel.set('');
      this.at = '';
      this.custom = '';
      this.reversible = false;
      this.slow = false;
      this.minutes = 1;
    } catch (e) {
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
