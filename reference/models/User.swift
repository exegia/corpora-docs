/// Directory user with profile fields.
public struct User: Codable, Equatable, Sendable {
    /// User identity.
    public var id: UUID
    /// Handle used in mentions and links, without the @.
    public var username: String
    /// Email address.
    public var email: String
    /// Full name, shown across Corpora.
    public var name: String?
    /// Portrait image URL; the UI falls back to initials.
    public var avatarUrl: String?
    /// One of VOCATIONS, or a value written before the list existed.
    public var vocation: String?
    /// One of TRADITIONS, or a value written before the list existed.
    public var tradition: String?
    /// Working languages, freeform.
    public var languages: String?
    /// Institution or society.
    public var affiliation: String?
    /// Personal or academic site, without the scheme.
    public var website: String?
    /// Short profile summary.
    public var bio: String?
    /// Account creation time.
    public var createdAt: Date
    /// Last profile update.
    public var updatedAt: Date?

    private enum CodingKeys: String, CodingKey {
        case id
        case username
        case email
        case name
        case avatarUrl = "avatar_url"
        case vocation
        case tradition
        case languages
        case affiliation
        case website
        case bio
        case createdAt = "created_at"
        case updatedAt = "updated_at"
    }

    public init(id: UUID, username: String, email: String, name: String? = nil, avatarUrl: String? = nil, vocation: String? = nil, tradition: String? = nil, languages: String? = nil, affiliation: String? = nil, website: String? = nil, bio: String? = nil, createdAt: Date, updatedAt: Date? = nil) {
        self.id = id
        self.username = username
        self.email = email
        self.name = name
        self.avatarUrl = avatarUrl
        self.vocation = vocation
        self.tradition = tradition
        self.languages = languages
        self.affiliation = affiliation
        self.website = website
        self.bio = bio
        self.createdAt = createdAt
        self.updatedAt = updatedAt
    }
}
