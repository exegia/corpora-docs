/// Organization or institution owning projects.
public struct Organization: Codable, Equatable, Sendable {
    /// Organization identity.
    public var id: UUID
    /// Organization name.
    public var name: String
    /// Organization website.
    public var website: String?
    /// Creation time.
    public var createdAt: Date

    private enum CodingKeys: String, CodingKey {
        case id
        case name
        case website
        case createdAt = "created_at"
    }

    public init(id: UUID, name: String, website: String? = nil, createdAt: Date) {
        self.id = id
        self.name = name
        self.website = website
        self.createdAt = createdAt
    }
}
