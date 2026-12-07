/// Workflow status for a project.
public enum ProjectStatus: String, Codable, Equatable, Sendable {
    case draft = "draft"
    case started = "started"
    case readyForReview = "ready-for-review"
    case published = "published"
    case failed = "failed"
}
