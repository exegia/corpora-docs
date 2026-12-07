/// Content category for categorized book types.
public enum CategoryType: String, Codable, Equatable, Sendable {
    case biblical = "biblical"
    case religious = "religious"
    case literary = "literary"
    case historical = "historical"
    case paratext = "paratext"
}
