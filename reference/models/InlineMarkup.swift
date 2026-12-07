/// Neutral representation of source inline markup.
public struct InlineMarkup: Codable, Equatable, Sendable {
    /// Neutral semantic classification of source inline markup.
    public var kind: InlineKind
    /// Source attributes with namespace-qualified keys; values are not resolved.
    public var attributes: [Property]

    public init(kind: InlineKind, attributes: [Property]) {
        self.kind = kind
        self.attributes = attributes
    }
}
