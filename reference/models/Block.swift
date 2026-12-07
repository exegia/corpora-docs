/// Leaf content node carrying canonical text.
public struct Block: Codable, Equatable, Sendable {
    /// Identity within the document.
    public var id: UInt64
    /// Namespaced semantic role, such as text:paragraph or manuscript:line.
    public var kind: String
    /// Canonical text to which byte offsets apply.
    public var text: String
    /// Descriptive properties.
    public var metadata: Metadata

    public init(id: UInt64, kind: String, text: String, metadata: Metadata) {
        self.id = id
        self.kind = kind
        self.text = text
        self.metadata = metadata
    }
}
