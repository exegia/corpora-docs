/// Library corpora loaded alongside a project's dataset.
public struct ProjectCorpusLink: Codable, Equatable, Sendable {
    /// Project.
    public var projectId: UUID
    /// Library corpus.
    public var corpusId: String
    /// Link creation time.
    public var linkedAt: Date

    private enum CodingKeys: String, CodingKey {
        case projectId = "project_id"
        case corpusId = "corpus_id"
        case linkedAt = "linked_at"
    }

    public init(projectId: UUID, corpusId: String, linkedAt: Date) {
        self.projectId = projectId
        self.corpusId = corpusId
        self.linkedAt = linkedAt
    }
}
