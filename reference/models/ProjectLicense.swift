/// Licence attached to a project. agreed_at pairs with agreed_by_user_id under a check constraint; pending exactly when agreed_at is null.
public struct ProjectLicense: Codable, Equatable, Sendable {
    /// Project.
    public var projectId: UUID
    /// Licence.
    public var licenceId: String
    /// Agreement timestamp; null while pending.
    public var agreedAt: Date?
    /// Agreeing user; null together with agreed_at.
    public var agreedByUserId: UUID?

    private enum CodingKeys: String, CodingKey {
        case projectId = "project_id"
        case licenceId = "licence_id"
        case agreedAt = "agreed_at"
        case agreedByUserId = "agreed_by_user_id"
    }

    public init(projectId: UUID, licenceId: String, agreedAt: Date? = nil, agreedByUserId: UUID? = nil) {
        self.projectId = projectId
        self.licenceId = licenceId
        self.agreedAt = agreedAt
        self.agreedByUserId = agreedByUserId
    }
}
