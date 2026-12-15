/// A scholarly project; scriptural types require languages (FR-006), categorized types require a category (FR-007).
public struct Project: Codable, Equatable, Sendable {
    /// Project identity.
    public var id: UUID
    /// Project name.
    public var name: String
    /// Project description.
    public var description: String?
    /// Workflow status.
    public var status: ProjectStatus
    /// Document type that drives conversion.
    public var type: DocumentType?
    /// Source languages for scriptural types; empty when not applicable.
    public var language: [LanguageType]?
    /// Content category for categorized types.
    public var category: CategoryType?
    /// Creating user; never null (FR-015).
    public var creatorId: UUID
    /// Owning organization.
    public var organizationId: UUID?
    /// Creation time.
    public var createdAt: Date
    /// Last update time.
    public var updatedAt: Date

    private enum CodingKeys: String, CodingKey {
        case id
        case name
        case description
        case status
        case type
        case language
        case category
        case creatorId = "creator_id"
        case organizationId = "organization_id"
        case createdAt = "created_at"
        case updatedAt = "updated_at"
    }

    public init(id: UUID, name: String, description: String? = nil, status: ProjectStatus, type: DocumentType? = nil, language: [LanguageType]? = nil, category: CategoryType? = nil, creatorId: UUID, organizationId: UUID? = nil, createdAt: Date, updatedAt: Date) {
        self.id = id
        self.name = name
        self.description = description
        self.status = status
        self.type = type
        self.language = language
        self.category = category
        self.creatorId = creatorId
        self.organizationId = organizationId
        self.createdAt = createdAt
        self.updatedAt = updatedAt
    }
}
