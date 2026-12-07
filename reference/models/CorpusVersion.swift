/// GET .../versions row - history.yml.
public struct CorpusVersion: Codable, Equatable, Sendable {
    /// Version id.
    public var id: String
    /// Version label.
    public var label: String
    /// Version title.
    public var title: String
    /// Version timestamp.
    public var at: String
    /// True for the current version.
    public var current: Bool
    /// Snapshot storage key.
    public var snapshotKey: String?
    /// Changed files.
    public var files: [CorpusVersionFile]?
    /// Version notes.
    public var notes: [String]?

    private enum CodingKeys: String, CodingKey {
        case id
        case label
        case title
        case at
        case current
        case snapshotKey = "snapshot_key"
        case files
        case notes
    }

    public init(id: String, label: String, title: String, at: String, current: Bool, snapshotKey: String? = nil, files: [CorpusVersionFile]? = nil, notes: [String]? = nil) {
        self.id = id
        self.label = label
        self.title = title
        self.at = at
        self.current = current
        self.snapshotKey = snapshotKey
        self.files = files
        self.notes = notes
    }
}
