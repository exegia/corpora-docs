/// Server-side conversion job lifecycle.
public enum JobStatus: String, Codable, Equatable, Sendable {
    case queued = "queued"
    case running = "running"
    case succeeded = "succeeded"
    case failed = "failed"
}
