/// Structural node containing ordered children.
public struct Section: Codable, Equatable, Sendable {
    /// Identity within the document.
    public var id: UInt64
    /// Namespaced semantic role, such as bible:chapter or paper:section.
    public var kind: String
    /// Optional display title.
    public var title: String?
    /// Ordered nested sections and blocks.
    public var children: [Node]
    /// Descriptive properties.
    public var metadata: Metadata

    public init(id: UInt64, kind: String, title: String? = nil, children: [Node], metadata: Metadata) {
        self.id = id
        self.kind = kind
        self.title = title
        self.children = children
        self.metadata = metadata
    }
}
