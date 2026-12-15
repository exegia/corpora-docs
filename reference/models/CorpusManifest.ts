/** The manifest.yml of a .corpus archive. The archive holds the manifest, the Text-Fabric dataset, the compiled cache and the version history; it contains neither the TEI nor the source file. */
export interface CorpusManifest {
  /** Always "corpus". */
  format: string
  /** Display name. */
  name: string
  /** Document type the dataset was built with. */
  documentType: DocumentType
  /** Version of that document type. */
  documentTypeVersion: string
  /** Slot node type of the dataset. */
  slotType: string
  /** Main language as a BCP 47 tag. */
  language: string | null
  /** Licence statement. */
  licence: string | null
  /** Format of the original file. */
  sourceFormat: SourceFormat
  /** SHA-256 of the original file, which is not in the archive. */
  sourceSha256: string
  /** SHA-256 of the TEI the dataset was built from, which is not in the archive. */
  teiSha256: string
  /** Name and version of each tool that produced the dataset. */
  tools: Record<string, string>
}
