/// Bibliographic and descriptive metadata.
public struct Metadata: Codable, Equatable, Sendable {
    /// Bibliographic title.
    public var title: String?
    /// Ordered creator names as supplied by the source.
    public var creators: [String]
    /// Language identifier as supplied; no normalization is imposed.
    public var language: String?
    /// Publisher name.
    public var publisher: String?
    /// Publication date, preserving uncertain or partial dates.
    public var date: String?
    /// Descriptive summary.
    public var description: String?
    /// External bibliographic identifier; distinct from domain identity.
    public var identifier: String?
    /// Rights or licence statement.
    public var rights: String?
    /// Subject terms.
    public var subjects: [String]
    /// Ordered, repeatable descriptive properties.
    public var properties: [Property]

    public init(title: String? = nil, creators: [String], language: String? = nil, publisher: String? = nil, date: String? = nil, description: String? = nil, identifier: String? = nil, rights: String? = nil, subjects: [String], properties: [Property]) {
        self.title = title
        self.creators = creators
        self.language = language
        self.publisher = publisher
        self.date = date
        self.description = description
        self.identifier = identifier
        self.rights = rights
        self.subjects = subjects
        self.properties = properties
    }
}
