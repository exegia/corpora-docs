/// Open Definition / OSD review verdict.
public enum LicenseConformance: String, Codable, Equatable, Sendable {
    case notReviewed = "not reviewed"
    case approved = "approved"
    case rejected = "rejected"
}
