/// Token within a passage.
public struct PassageToken: Codable, Equatable, Sendable {
    /// Token text.
    public var text: String
    /// Following whitespace or punctuation.
    public var after: String
    /// Node number.
    public var node: Int64?

    public init(text: String, after: String, node: Int64? = nil) {
        self.text = text
        self.after = after
        self.node = node
    }
}
