/// The manifest.yml of a .corpus archive. The archive holds the manifest, the Text-Fabric dataset, the compiled cache and the version history; it contains neither the TEI nor the source file.
public struct CorpusManifest: Codable, Equatable, Sendable {
    /// Always "corpus".
    public var format: String
    /// Display name.
    public var name: String
    /// Document type the dataset was built with.
    public var documentType: DocumentType
    /// Version of that document type.
    public var documentTypeVersion: String
    /// Slot node type of the dataset.
    public var slotType: String
    /// Main language as a BCP 47 tag.
    public var language: String?
    /// Licence statement.
    public var licence: String?
    /// Format of the original file.
    public var sourceFormat: SourceFormat
    /// SHA-256 of the original file, which is not in the archive.
    public var sourceSha256: String
    /// SHA-256 of the TEI the dataset was built from, which is not in the archive.
    public var teiSha256: String
    /// Name and version of each tool that produced the dataset.
    public var tools: [String: String]

    private enum CodingKeys: String, CodingKey {
        case format
        case name
        case documentType = "document_type"
        case documentTypeVersion = "document_type_version"
        case slotType = "slot_type"
        case language
        case licence
        case sourceFormat = "source_format"
        case sourceSha256 = "source_sha256"
        case teiSha256 = "tei_sha256"
        case tools
    }

    public init(format: String, name: String, documentType: DocumentType, documentTypeVersion: String, slotType: String, language: String? = nil, licence: String? = nil, sourceFormat: SourceFormat, sourceSha256: String, teiSha256: String, tools: [String: String]) {
        self.format = format
        self.name = name
        self.documentType = documentType
        self.documentTypeVersion = documentTypeVersion
        self.slotType = slotType
        self.language = language
        self.licence = licence
        self.sourceFormat = sourceFormat
        self.sourceSha256 = sourceSha256
        self.teiSha256 = teiSha256
        self.tools = tools
    }
}
