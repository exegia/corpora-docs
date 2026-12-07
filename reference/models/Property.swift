/// Ordered, repeatable descriptive property.
public struct Property: Codable, Equatable, Sendable {
    /// Namespaced property key.
    public var key: String
    /// Textual descriptive value; structured analysis belongs in typed annotations.
    public var value: String

    public init(key: String, value: String) {
        self.key = key
        self.value = value
    }
}
