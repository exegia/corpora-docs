/// Published corpus in the library catalog.
public struct LibraryCorpus: Codable, Equatable, Sendable {
    /// Unique corpus identifier.
    public var uid: String
    /// Display name.
    public var name: String
    /// Primary language.
    public var language: String?
    /// Corpus type.
    public var type: String?
    /// Content category.
    public var category: String?
    /// Corpus version.
    public var version: String
    /// Availability flag.
    public var available: Bool

    public init(uid: String, name: String, language: String? = nil, type: String? = nil, category: String? = nil, version: String, available: Bool) {
        self.uid = uid
        self.name = name
        self.language = language
        self.type = type
        self.category = category
        self.version = version
        self.available = available
    }
}
