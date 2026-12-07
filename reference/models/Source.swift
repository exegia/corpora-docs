/// Reference to external evidence; never fetched by this crate.
public struct Source: Codable, Equatable, Sendable {
    /// Opaque source locator.
    public var locator: String
    /// Human-readable source description.
    public var description: String?
    /// Source format label, such as tei or epub; extensible, not a parser registry.
    public var format: String?

    public init(locator: String, description: String? = nil, format: String? = nil) {
        self.locator = locator
        self.description = description
        self.format = format
    }
}
