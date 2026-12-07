/// Statistics for one node type.
public struct NodeTypeCount: Codable, Equatable, Sendable {
    /// Node type name.
    public var type: String
    /// Number of nodes.
    public var count: Int64
    /// Average slot count.
    public var avgSlots: Double?
    /// True for the slot type.
    public var isSlot: Bool?

    private enum CodingKeys: String, CodingKey {
        case type
        case count
        case avgSlots = "avg_slots"
        case isSlot = "is_slot"
    }

    public init(type: String, count: Int64, avgSlots: Double? = nil, isSlot: Bool? = nil) {
        self.type = type
        self.count = count
        self.avgSlots = avgSlots
        self.isSlot = isSlot
    }
}
