# src/MultiClod.App/SessionActivityTracker.cs

- TurnOutcome · enum · L6-L11 — internal enum TurnOutcome
- SessionActivityTracker · class · L31-L258 — internal sealed class SessionActivityTracker
- OutstandingBackgroundTasks · variable · L75-L75 — public int OutstandingBackgroundTasks => this.outstandingBackgroundTasks;
- Activity · variable · L98-L108 — public SessionActivity Activity =>
- Seed · method · L116-L135 — public void Seed(SessionActivity activity)
- OnTurnStarted · method · L138-L147 — public void OnTurnStarted(string? promptId)
- OnQuestionAsked · method · L150-L150 — public void OnQuestionAsked(string? promptId) => this.unansweredQuestionPromptId = promptId ?? SeededQuestionPromptId;
- OnPermissionPromptRaised · method · L156-L162 — public void OnPermissionPromptRaised()
- OnTurnEnded · method · L169-L196 — public void OnTurnEnded(string? promptId, int? outstandingBackgroundTasks)
- OnBackgroundTasksReported · method · L202-L203 — public void OnBackgroundTasksReported(int outstandingBackgroundTasks) =>
- OnInterrupted · method · L209-L217 — public void OnInterrupted()
- OnApiErrorDetected · method · L225-L232 — public void OnApiErrorDetected()
- Reset · method · L235-L245 — public void Reset()
- MarkSeen · method · L251-L257 — public void MarkSeen()
