/// Origin and transformation history of a value.
public struct Provenance: Codable, Equatable, Sendable {
    /// Namespaced derivation method, for example source:transcription or ai:inference.
    public var method: String
    /// Responsible person, software, or model and version.
    public var agent: String?
    /// Evidence consulted.
    public var sources: [Source]
    /// Inputs from which this value was derived.
    public var derivedFrom: [Reference]

    private enum CodingKeys: String, CodingKey {
        case method
        case agent
        case sources
        case derivedFrom = "derived_from"
    }

    public init(method: String, agent: String? = nil, sources: [Source], derivedFrom: [Reference]) {
        self.method = method
        self.agent = agent
        self.sources = sources
        self.derivedFrom = derivedFrom
    }
}
