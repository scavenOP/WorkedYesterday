# WorkedYesterday evidence pack

[Stage 8 automation evidence](STAGE_8.md)

[Stage 7 deployment evidence](STAGE_7.md) · [Release workflow](../../.github/workflows/ship.yml)

## Stage 6 · Document

The owner authorized merging [PR #1](https://github.com/scavenOP/WorkedYesterday/pull/1). GitHub preserved the history in merge commit 297beb4. Low effort was recommended for documentation. The actual selector settings were not confirmed.

| Date | Stage | Capability | Model | Effort | Reason | Task | Commit | Verification | Result | Effort change |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-28 | 6 Document | Playwright and GIF encoding | Unconfirmed | Unconfirmed | Demonstrate the running app | Write the [README](../../README.md) and capture the [demo](../demo.gif) | 940f89c | Captured a fresh simulated case through report preview. Pillow was unavailable. Used gifenc and corrected an ambiguous cleanup locator. | Six frames decoded successfully | Unconfirmed |
| 2026-12-28 | 6 Document | Source inspection and PowerShell | Unconfirmed | Unconfirmed | Show the implemented workflow | Describe [architecture](../architecture.md), limits and [HTTP API](../api.md) | 49e7bdd | Ran the documented example in a new cookie jar and deleted the demo | Winner 2, backup upload | Unconfirmed |
| 2026-12-29 | 6 Document | Local validation and Git | Unconfirmed | Unconfirmed | Verify documentation before committing | Check links and animation | 940f89c, 49e7bdd | Initial link scan misread PowerShell. Approval quota delayed commits. Excluded fenced code, decoded frames again and retried Git with index permission. | 19 local links resolved and six distinct 1080 × 830 frames verified | Unconfirmed |

## Earlier stages

[Stage 5 review findings, fixes and verification](STAGE_5.md) · [Benchmark replay](REVIEW_BENCHMARK.md) · [New seed](REVIEW_HOLDOUT.md)

[Stage 4 tests and reproduction steps](STAGE_4.md) · [Benchmark results](BENCHMARK.md)

[Stage 3 build evidence, local run instructions and known gaps](STAGE_3.md)

Workshop date supplied by the participant. The [selector screenshot](model-medium.png) shows GPT-6.3 Astra at Medium. The owner confirmed this selection for Stage 2. It does not establish the settings of earlier calls. Stage review screenshots and public commit links are pending.

| Date | Stage | Capability | Model | Effort | Why | Prompt summary | Commit or PR | Verification | Result | Effort change |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-28 | 1 Understand | Workspace inspection and Git | GPT-6.3 (reported) | Unconfirmed | Preserve the original brief | Read the prompt and start | Root commit | Read the brief and checked Git status | Git initialized. Ownership check failed across Windows accounts and sandbox refresh failed twice. | None reported |
| 2026-12-28 | 1 Understand | Web search and document drafting | GPT-6.3 (reported) | Unconfirmed | Check overlapping tools and event rules | Research alternatives and set milestones | See Git history for [problem.md](../problem.md) | First search parser failed. Retried and read official results linked in the brief. | Three documented alternatives. Exact deadline and stage names unverified. | None reported |
| 2026-12-28 | 1 Understand | Git recovery | GPT-6.3 (reported) | Unconfirmed | Keep trust local to each invocation | Save the original brief | 4d60809 | Git reported a successful root commit with both files | Command-scoped directory exception worked | None reported |
| 2026-12-28 | 1 Understand | Participant accounts | N/A | N/A | Understand household troubleshooting | Collect [five accounts](../interviews.md) | See interview file history | Owner confirmed all five interviews and consent for anonymous summaries. Interview dates unknown. | 5 of 5 reported by owner | N/A |
| 2026-12-28 | 1 Understand | File and screenshot review | GPT-6.3 Astra | Medium | Separate scenarios from evidence | Review five submissions and selector | 3bc648d | Read all five source labels and compared screenshot hashes after a sandbox launch failure and approved retry | Initially classified as mock based on source labels. See clarification below. | None |
| 2026-12-28 | 2 Plan | Specification drafting | GPT-6.3 Astra | Medium | First planning pass with owner confirmation | Plan workflow and storage | 84f697b | Counted 16 acceptance criteria and checked 15 local links across docs | Six plan documents, all checked links resolved | None |
| 2026-12-28 | 2 Plan | Web research | GPT-6.3 Astra | Medium | Check technology and security assumptions | Record architecture and threats | 84f697b | Read Microsoft, Angular and OWASP sources linked in the plan | Version choices provisional until scaffolding. Hosting checks pending. | None |
| 2026-12-28 | 2 Plan | JavaScript calculation | GPT-6.3 Astra | Medium | Check scoring before implementation | Work through three suspects and plan benchmark | 84f697b | Enumerated seven subsets and recomputed consecutive Works updates | A won at 0.25623 bits/min. Posterior 85.7% then 98.2%. No engine tests or benchmark run. | None |
| 2026-12-28 | 1 Understand | Editorial review | Unconfirmed for this edit | Unconfirmed | Preserve attribution and uncertainty | Rewrite summaries and align planning references | See interview file history | Compared summaries with the five supplied accounts and owner clarification | Anonymous paraphrases prepared. Sandbox launch failed, then approved reads succeeded. | None reported |

## Source clarification

The five files supplied on 28 December 2026 had “Mock interview” in their names and described the incidents and people as invented. The project owner subsequently identified those labels as incorrect, confirmed the interviews were real and reported permission from all five participants to publish anonymous summaries. The count relies on that confirmation. Independent verification was not done. The original files remain unchanged outside the repository.
