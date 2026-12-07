/// Formats the conversion service accepts; .xml routes to tei (corpora-py#105).
public enum SourceFormat: String, Codable, Equatable, Sendable {
    case epub = "epub"
    case html = "html"
    case tei = "tei"
    case pdf = "pdf"
    case plain = "plain"
    case tfZip = "tf_zip"
    case teiZip = "tei_zip"
}
