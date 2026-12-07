/// One changed file in a corpus version.
public struct CorpusVersionFile: Codable, Equatable, Sendable {
    /// File path.
    public var path: String
    /// Change kind.
    public var kind: VersionFileKind

    public init(path: String, kind: VersionFileKind) {
        self.path = path
        self.kind = kind
    }
}
