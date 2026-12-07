/// Unicode scalar range within a block's text.
public struct TextRange: Codable, Equatable, Sendable {
    /// Start offset, inclusive.
    public var start: UInt32
    /// End offset, exclusive.
    public var end: UInt32

    public init(start: UInt32, end: UInt32) {
        self.start = start
        self.end = end
    }
}
