/// Lifecycle status of a licence.
public enum LicenseStatus: String, Codable, Equatable, Sendable {
    case active = "active"
    case retired = "retired"
    case superseded = "superseded"
}
