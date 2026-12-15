/// Owner-scoped export of a corpus report operation on an immutable source archive.
public struct CorpusReport: Codable, Equatable, Sendable {
    /// Digest of the worker version, input archive and operation options.
    public var cacheKey: String
    /// SHA-256 of the input ZIP bytes.
    public var sourceDigest: String
    /// Report operation used to create the export.
    public var operation: String
    /// Base64-encoded ZIP containing the portable report files.
    public var archiveBase64: String
    /// TEI validation outcome when applicable.
    public var validationPassed: Bool?

    private enum CodingKeys: String, CodingKey {
        case cacheKey = "cache_key"
        case sourceDigest = "source_digest"
        case operation
        case archiveBase64 = "archive_base64"
        case validationPassed = "validation_passed"
    }

    public init(cacheKey: String, sourceDigest: String, operation: String, archiveBase64: String, validationPassed: Bool? = nil) {
        self.cacheKey = cacheKey
        self.sourceDigest = sourceDigest
        self.operation = operation
        self.archiveBase64 = archiveBase64
        self.validationPassed = validationPassed
    }
}
