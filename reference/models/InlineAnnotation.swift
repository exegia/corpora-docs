/// An inline markup annotation anchored to a corpus location, with provenance.
public struct InlineAnnotation: Codable, Equatable, Sendable {
    /// Anchored corpus location; requires a block node and range.
    public var target: Reference
    /// The inline markup payload.
    public var value: InlineMarkup
    /// Origin of this annotation.
    public var provenance: Provenance

    public init(target: Reference, value: InlineMarkup, provenance: Provenance) {
        self.target = target
        self.value = value
        self.provenance = provenance
    }
}
