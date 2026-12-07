/// Discovery metadata from corpus manifests.
public struct CorpusDescriptor: Codable, Equatable, Sendable {
    /// Manifest display name.
    public var name: String?
    /// Manifest description.
    public var description: String?
    /// Manifest language identifier.
    public var language: String?
    /// Extensible manifest type.
    public var kind: CorpusType?
    /// Source corpus version; distinct from crate version.
    public var version: String?
    /// Manifest licence statement.
    public var licence: String?

    public init(name: String? = nil, description: String? = nil, language: String? = nil, kind: CorpusType? = nil, version: String? = nil, licence: String? = nil) {
        self.name = name
        self.description = description
        self.language = language
        self.kind = kind
        self.version = version
        self.licence = licence
    }
}
