/// Hierarchical section index.
public struct IndexSections: Codable, Equatable, Sendable {
    /// Section level names.
    public var levels: [String]
    /// Top-level items.
    public var items: [IndexItem]

    public init(levels: [String], items: [IndexItem]) {
        self.levels = levels
        self.items = items
    }
}
