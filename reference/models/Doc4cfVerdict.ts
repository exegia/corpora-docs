/** Versioned TEI feature coverage check bound to an inventory source digest. */
export interface Doc4cfVerdict {
  /** Version of the Corpora verdict format. */
  schemaVersion: string
  /** Whether all TEI coverage rules passed. */
  passed: boolean
  /** Digest measured by the Doc4CF inventory. */
  sourceSha256: string
  /** Feature name, expected coverage and observed measurements for each violation. */
  findings: Record<string, unknown>[]
}
