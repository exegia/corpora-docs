/// A single token with its exact trailing separator.
public struct Token: Codable, Equatable, Sendable {
    /// Token text without normalization.
    public var text: String
    /// Exact following whitespace or punctuation.
    public var after: String

    public init(text: String, after: String) {
        self.text = text
        self.after = after
    }
}
