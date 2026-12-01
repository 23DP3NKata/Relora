type MaterialRow = {
  materialId: string
  percentage: number | null
}

// Returns a translation key with the problem or null when percentages are fine
// Used while typing and when going to the next step
export function getMaterialsPercentError(materials: MaterialRow[]): string | null {
  const chosen = materials.filter((material) => material.materialId)

  const outOfRange = chosen.some(
    (material) =>
      typeof material.percentage === "number" &&
      (material.percentage < 0 || material.percentage > 100),
  )
  if (outOfRange) {
    return "sell.materialsPercentRange"
  }

  const allFilled = chosen.length > 0 && chosen.every((material) => typeof material.percentage === "number")
  if (allFilled) {
    const total = chosen.reduce((sum, material) => sum + (material.percentage ?? 0), 0)
    if (total !== 100) {
      return "sell.materialsPercentSum"
    }
  }

  return null
}
