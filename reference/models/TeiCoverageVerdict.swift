/// Versioned TEI feature coverage check bound to an inventory source digest.
public struct TeiCoverageVerdict: Codable, Equatable, Sendable {
    /// Version of the Corpora verdict format.
    public var schemaVersion: String
    /// Whether all TEI coverage rules passed.
    public var passed: Bool
    /// Digest measured by the feature inventory.
    public var sourceSha256: String
    /// Feature name, expected coverage and observed measurements for each violation.
    public var findings: [[String: JSONValue]]

    private enum CodingKeys: String, CodingKey {
        case schemaVersion = "schema_version"
        case passed
        case sourceSha256 = "source_sha256"
        case findings
    }

    public init(schemaVersion: String, passed: Bool, sourceSha256: String, findings: [[String: JSONValue]]) {
        self.schemaVersion = schemaVersion
        self.passed = passed
        self.sourceSha256 = sourceSha256
        self.findings = findings
    }
}
