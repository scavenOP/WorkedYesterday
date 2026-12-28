# Inference and experiment selection

The engine is deterministic pure C#. Inputs are structured events, safety decisions, frozen prior counts, a clock and a versioned configuration. Output includes reasons, excluded actions and probabilities. All numeric defaults below are proposed for testing. They have no field calibration.

## Evidence window and priors

Let g be the last comparable good observation before the opening failure b. Include active changes in (g,b]. Ask about ambiguous times before ranking. Later discoveries with unknown onset remain observations. Missing g or unresolved order means insufficient evidence. With no candidates offer a handoff. A cause predating g with a delayed effect is a known blind spot.

Use one hypothesis per candidate and H0 for none of the logged changes. Reserve 0.20 for H0. Divide 0.80 proportionally to these positive weights.

    w_i = category_i × 2^(-(b - time_i)/7 days) × (1 + confirmed_i)/(2 + exposed_i)

Category weight is 2 for a preset directly related to the check (e.g. network activity for Wi-Fi) and 1 otherwise. Count prior independently resolved incidents on this Thing that included the category once each as exposures. Count those confirmed in that category as successes. Never learn from an engine guess. Keep irreversible candidates in the distribution.

## Replay

Condition on g as the baseline. For each change keep latent onset lag values 0 and D with equal weight, collapsing duplicates when D is zero. D is a preset delay, initially zero for immediate effects or 30 minutes for slow ones. A change predicts Broken if active and its onset has passed. Undo and restore take effect after the same latent lag. Replay transitions by effective time. H0 predicts a persistent external fault from b onward.

For each independent comparable check from b onward, multiply each joint cause and lag weight by 1−ε for agreement or ε otherwise. Normalize using log weights and sum over lag for each cause. Use ε = 0.10 by default or 0.25 for intermittent faults. Never reset lag weights between observations. A pending outcome within D can inform the lag but cannot confirm a verdict. Within a five-minute window for the same configuration, retain repeats in the timeline and use only the first check for inference. A changed check definition starts a separate comparison.

## Next action

A safety block supersedes all scores. Allow only vetted, reversible presets explicitly confirmed safe, active and available. Enumerate singles, pairs and triples among up to 12 eligible changes with the highest posterior, breaking ties by ID. Include a mature recheck when awaiting confirmation. Never suggest restoring a suspected fault. For each action a, project its actual configuration after the maximum delay and the independence window.

    H(p) = −Σ p_i log2(p_i)                  with 0 log 0 = 0
    P(y|a) = Σ P(i,lag) P(y|i,lag,a)
    gain(a) = H(p) − Σ_y P(y|a) H(p after y,a)
    score(a) = gain(a) / (1 + Σ undo minutes + wait minutes)

Entropy is over causes after marginalizing lag. The one minute covers the check. Choose the highest score, then lower cost, smaller set and stable ID order. A group is a single observation. Apply the reported set only. If every gain is below 0.01 bits, stop with insufficient evidence unless a verdict is already supported. This bounded search can miss a better larger group.

## Worked fixture

Inject an already normalized post-failure distribution A/B/C/H0 = 0.40/0.30/0.20/0.10 to isolate scoring from priors. Immediate effects, ε = 0.10, undo costs 1/2/4 minutes, zero extra wait. For A alone, P(Works) = 0.4 × 0.9 + 0.6 × 0.1 = 0.42. Gain is 0.51246 bits, or 0.25623 bits/minute. Every other action costs at least three minutes and can gain at most 1 − H(binary 0.1) = 0.53101 bits. A wins. Works gives A = 0.36/0.42 = 0.85714. Broken gives A = 0.04/0.58 = 0.06897. A second independent Works gives 0.98182.

## Stopping rules

Require a named leader at least 0.85, a margin of 0.25 over the runner-up, two independent mature successes after its undo, and evidence separating it from any jointly undone alternative. Otherwise say “not enough evidence”. H0 leading means an unlogged cause remains plausible. Never treat that as proof of a specific external problem.

For each joint hypothesis count mismatches across n independent mature checks. With n ≥ 4, flag “no single change explains these checks” if even the smallest mismatch count has upper-tail probability below 0.05 under Binomial(n, ε). Include H0. Suppress a verdict on conflict. This heuristic can miss interacting causes. Safety always takes priority.

## Stage 4 benchmark protocol

Freeze seed 28122026 and persist generated inputs. Generate 1,200 cases, 200 each for immediate, intermittent, delayed, irreversible culprit, unlogged cause and two simultaneous causes. Use 3–10 changes with random ages, effort 1–10 minutes and randomized ordering. Select hidden causes independently of scoring weights. Two-cause cases stay broken while either cause remains active. Provide identical baseline histories and pre-generated noise by case and observation index to each policy. Hide truth until scoring.

Compare the planner, newest eligible first and a seeded random eligible permutation. Baselines undo singles. Share eligibility, inference, maturity, confirmation rules and a ten-observation budget. Count confirmation checks and group size separately. Report mean and median experiments, elapsed effort, top-one correctness over all single-cause cases, verdict coverage, accuracy among verdicts, false verdicts, abstentions, H0 ranking and conflict detection by stratum. Report exhausted cases separately and include them at budget in capped step comparisons. Publish raw counts, seeds and losing examples. No benchmark has been run.
