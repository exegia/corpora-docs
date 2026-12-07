/// Conversion pipeline step.
public enum ConversionStepId: String, Codable, Equatable, Sendable {
    case receive = "receive"
    case validate = "validate"
    case convert = "convert"
    case index = "index"
}
