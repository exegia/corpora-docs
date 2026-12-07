/// Kind of change recorded in a corpus version.
public enum VersionFileKind: String, Codable, Equatable, Sendable {
    case added = "added"
    case modified = "modified"
    case deleted = "deleted"
}
