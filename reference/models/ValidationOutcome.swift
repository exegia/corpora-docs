/// Verdict of the post-conversion validation (corpora-py POST /validate).
public struct ValidationOutcome: Codable, Equatable, Sendable {
    /// Validation verdict.
    public var status: ValidationStatus
    /// Failure reasons.
    public var reasons: [String]?
    /// Raw CorpusStats (max_slot, node_types, node_features, edge_features).
    public var stats: [String: Int64]?

    public init(status: ValidationStatus, reasons: [String]? = nil, stats: [String: Int64]? = nil) {
        self.status = status
        self.reasons = reasons
        self.stats = stats
    }
}
