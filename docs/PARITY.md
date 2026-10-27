# Windows/macOS parity gate
A feature is complete only when shared behaviour and applicable platform checks have evidence on the same application source/configuration. Build failure or untested native behaviour on one OS must not be disguised as completion.

| Capability | Windows x64 | macOS ARM64 | Required evidence |
|---|---|---|---|
| Pinned source acquired | Local revision verified | Hosted checkout planned | Exact Handy SHA |
| Frontend build | Hosted pending | Hosted pending | Baseline workflow |
| Native debug compilation | Hosted pending | Hosted pending | Baseline workflow |
| Local ASR/transformation | Not tested | Not tested | Synthetic offline/model suite |
| Microphone/Bluetooth lifecycle | Not tested | Not tested | Native manual/fault tests |
| Hotkeys and focus | Not tested | Not tested | Native interaction matrix |
| Review/paste/session cancellation | Not tested | Not tested | AT03/AT11/AT17/AT18 |
| EHR target behaviour | Not tested | Not tested | Approved target-system evidence |
| Privacy and retention controls | Not implemented/verified | Not implemented/verified | AT01/AT02/AT16/AT19 |

Default architecture: shared core/UI with narrow native adapters. No separate platform feature branches treated as products. Each PR identifies Windows/Mac impact, runs applicable shared and native checks, and documents exceptions with owner/revisit point. Hosted builds do not replace interactive validation. Intel macOS and Windows ARM64 are not covered by this initial two-target experiment.
