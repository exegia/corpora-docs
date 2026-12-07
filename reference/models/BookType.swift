/// Classification of textual works.
public enum BookType: String, Codable, Equatable, Sendable {
    case bible = "bible"
    case commentary = "commentary"
    case lexicon = "lexicon"
    case biography = "biography"
    case review = "review"
    case manuscript = "manuscript"
    case tanakh = "tanakh"
    case quran = "quran"
    case apocrypha = "apocrypha"
    case regular = "regular"
}
