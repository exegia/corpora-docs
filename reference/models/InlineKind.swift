/// Neutral semantic classification of source inline markup.
public enum InlineKind: String, Codable, Equatable, Sendable {
    case emphasis = "emphasis"
    case strong = "strong"
    case quote = "quote"
    case note = "note"
    case reference = "reference"
    case foreign = "foreign"
    case term = "term"
    case correction = "correction"
    case supplied = "supplied"
    case unclear = "unclear"
    case other = "other"
}
