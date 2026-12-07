/// One commit from the corpus' nested .git, newest first.
public struct CorpusCommit: Codable, Equatable, Sendable {
    /// Commit record identity.
    public var id: UUID
    /// Parent corpus document.
    public var documentId: UUID
    /// Commit SHA.
    public var sha: String
    /// Commit message.
    public var message: String
    /// Author name.
    public var authorName: String?
    /// Author email.
    public var authorEmail: String?
    /// Branch name.
    public var branch: String?
    /// Commit timestamp.
    public var committedAt: Date?

    private enum CodingKeys: String, CodingKey {
        case id
        case documentId = "document_id"
        case sha
        case message
        case authorName = "author_name"
        case authorEmail = "author_email"
        case branch
        case committedAt = "committed_at"
    }

    public init(id: UUID, documentId: UUID, sha: String, message: String, authorName: String? = nil, authorEmail: String? = nil, branch: String? = nil, committedAt: Date? = nil) {
        self.id = id
        self.documentId = documentId
        self.sha = sha
        self.message = message
        self.authorName = authorName
        self.authorEmail = authorEmail
        self.branch = branch
        self.committedAt = committedAt
    }
}
