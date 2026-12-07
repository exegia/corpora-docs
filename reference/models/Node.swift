/// A document content node: a structural section or a leaf block.
public enum Node: Codable, Equatable, Sendable {
    case section(Section)
    case block(Block)

    private enum CodingKeys: String, CodingKey { case type }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        switch try container.decode(String.self, forKey: .type) {
        case "section": self = .section(try Section(from: decoder))
        case "block": self = .block(try Block(from: decoder))
        case let tag:
            throw DecodingError.dataCorruptedError(forKey: .type, in: container, debugDescription: "unknown Node type \(tag)")
        }
    }

    public func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        switch self {
        case .section(let value):
            try container.encode("section", forKey: .type)
            try value.encode(to: encoder)
        case .block(let value):
            try container.encode("block", forKey: .type)
            try value.encode(to: encoder)
        }
    }
}
