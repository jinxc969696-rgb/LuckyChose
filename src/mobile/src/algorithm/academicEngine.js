/**
 * 学术算法引擎 (JavaScript版)
 * 基于加权马尔可夫链的双色球/大乐透预测模型
 */

class AcademicEngine {
  constructor(lotteryType = 1) {
    this.lotteryType = lotteryType // 1=双色球, 2=大乐透
    this.params = this.getParams()
  }

  getParams() {
    if (this.lotteryType === 2) {
      return {
        frontMin: 1, frontMax: 35, frontCount: 5,
        backMin: 1, backMax: 12, backCount: 2,
        minSum: 60, maxSum: 120, fallbackMinSum: 50, fallbackMaxSum: 150,
        splitHot: 11, splitWarm: 11, splitCold: 11,
        fromHot: 2, fromWarm: 2, fromCold: 1,
        z1End: 12, z2End: 24
      }
    }
    return {
      frontMin: 1, frontMax: 33, frontCount: 6,
      backMin: 1, backMax: 16, backCount: 1,
      minSum: 80, maxSum: 130, fallbackMinSum: 70, fallbackMaxSum: 150,
      splitHot: 11, splitWarm: 11, splitCold: 11,
      fromHot: 3, fromWarm: 2, fromCold: 1,
      z1End: 11, z2End: 22
    }
  }

  /** 蓝球预测：加权马尔可夫链 */
  predictBlue(historySequence, lastN = 4) {
    const { backMin, backMax } = this.params
    const size = backMax - backMin + 1
    const weights = [0.1, 0.2, 0.3, 0.4]

    if (!historySequence || historySequence.length < 2) {
      return Array.from({ length: size }, (_, i) => i + backMin)
    }

    // 构建转移计数矩阵
    const counts = Array.from({ length: size }, () => new Array(size).fill(0))
    for (let i = 0; i < historySequence.length - 1; i++) {
      const prev = historySequence[i] - backMin
      const curr = historySequence[i + 1] - backMin
      if (prev >= 0 && prev < size && curr >= 0 && curr < size) {
        counts[prev][curr]++
      }
    }

    // 构建概率矩阵（行归一化）
    const probs = Array.from({ length: size }, () => new Array(size).fill(0))
    for (let i = 0; i < size; i++) {
      const rowSum = counts[i].reduce((a, b) => a + b, 0)
      if (rowSum === 0) {
        probs[i].fill(1 / size)
      } else {
        for (let j = 0; j < size; j++) {
          probs[i][j] = counts[i][j] / rowSum
        }
      }
    }

    // 取最近N期
    const recent = historySequence.slice(-Math.min(lastN, historySequence.length))
    const finalProb = new Array(size).fill(0)

    for (let i = 0; i < recent.length; i++) {
      const state = recent[i] - backMin
      const w = i < weights.length ? weights[i] : weights[weights.length - 1]
      if (state >= 0 && state < size) {
        for (let j = 0; j < size; j++) {
          finalProb[j] += w * probs[state][j]
        }
      }
    }

    // 按概率降序排列
    return finalProb
      .map((p, i) => ({ num: i + backMin, prob: p }))
      .sort((a, b) => b.prob - a.prob)
      .slice(0, 5)
      .map(x => x.num)
  }

  /** 红球组合：频率统计 + 约束优化 */
  generateReds(historicalRedBalls, targetCount = 5) {
    const p = this.params
    const freq = {}
    for (let n = p.frontMin; n <= p.frontMax; n++) freq[n] = 0

    for (const balls of historicalRedBalls) {
      for (const ball of balls) {
        if (freq[ball] !== undefined) freq[ball]++
      }
    }

    const sorted = Object.entries(freq)
      .sort((a, b) => b[1] - a[1])
      .map(x => parseInt(x[0]))

    const hot = sorted.slice(0, p.splitHot)
    const warm = sorted.slice(p.splitHot, p.splitHot + p.splitWarm)
    const cold = sorted.slice(p.splitHot + p.splitWarm)

    const result = []
    let attempts = 0
    const maxAttempts = targetCount * 1000

    while (result.length < targetCount && attempts < maxAttempts) {
      attempts++
      const combo = [
        ...this.pickRandom(hot, p.fromHot),
        ...this.pickRandom(warm, p.fromWarm),
        ...this.pickRandom(cold, p.fromCold),
      ].sort((a, b) => a - b)

      if (this.isValid(combo, p.minSum, p.maxSum, p)) {
        result.push([...combo])
      }
    }

    // 回退机制
    if (result.length < targetCount) {
      attempts = 0
      while (result.length < targetCount && attempts < maxAttempts) {
        attempts++
        const combo = [
          ...this.pickRandom(hot, p.fromHot),
          ...this.pickRandom(warm, p.fromWarm),
          ...this.pickRandom(cold, p.fromCold),
        ].sort((a, b) => a - b)

        if (this.isValid(combo, p.fallbackMinSum, p.fallbackMaxSum, p)) {
          result.push([...combo])
        }
      }
    }

    return result
  }

  pickRandom(arr, count) {
    const picked = [...arr]
    const result = []
    for (let i = 0; i < count && picked.length > 0; i++) {
      const idx = Math.floor(Math.random() * picked.length)
      result.push(picked[idx])
      picked.splice(idx, 1)
    }
    return result
  }

  isValid(combo, minSum, maxSum, p) {
    return this.checkSum(combo, minSum, maxSum)
      && this.checkOddEven(combo)
      && this.checkZone(combo, p.z1End, p.z2End)
      && this.checkConsecutive(combo)
  }

  checkSum(combo, min, max) {
    const sum = combo.reduce((a, b) => a + b, 0)
    return sum >= min && sum <= max
  }

  checkOddEven(combo) {
    const odd = combo.filter(n => n % 2 === 1).length
    const even = combo.length - odd
    return (odd === 3 && even === 3) || (odd === 4 && even === 2) || (odd === 2 && even === 4)
  }

  checkZone(combo, z1End, z2End) {
    const z1 = combo.filter(n => n <= z1End).length
    const z2 = combo.filter(n => n > z1End && n <= z2End).length
    const z3 = combo.length - z1 - z2
    return z1 >= 1 && z1 <= 3 && z2 >= 1 && z2 <= 3 && z3 >= 1 && z3 <= 3
  }

  checkConsecutive(combo) {
    let pairs = 0
    for (let i = 0; i < combo.length - 1; i++) {
      if (combo[i + 1] - combo[i] === 1) pairs++
    }
    return pairs <= 1
  }

  /** 完整预测 */
  generate(historyData, count = 5) {
    if (!historyData || historyData.length < 10) {
      return this.generateFallback(count)
    }

    const sorted = [...historyData].sort((a, b) => new Date(a.drawDate) - new Date(b.drawDate))
    const blueSeq = sorted.map(d => d.blue1)
    const redHistory = sorted.map(d => {
      const reds = [d.red1, d.red2, d.red3, d.red4, d.red5]
      if (d.red6) reds.push(d.red6)
      return reds
    })

    const blueCandidates = this.predictBlue(blueSeq, 4)
    const redCombos = this.generateReds(redHistory, count)

    const numbers = redCombos.map((combo, i) => {
      const blue = blueCandidates[i % blueCandidates.length]
      return {
        reds: combo,
        blue: blue,
        metadata: {
          sum: combo.reduce((a, b) => a + b, 0),
          oddEven: `${combo.filter(n => n % 2 === 1).length}:${combo.filter(n => n % 2 === 0).length}`,
        }
      }
    })

    return {
      numbers,
      algorithmInfo: {
        name: '加权马尔可夫链 + 频率组合',
        description: '基于最近历史开奖数据，使用加权马尔可夫链预测蓝球，频率统计+多约束优化生成红球组合。',
        blueMethod: `最近4期加权马尔可夫链（权重：0.1, 0.2, 0.3, 0.4）`,
        redMethod: `热(${this.params.fromHot}):温(${this.params.fromWarm}):冷(${this.params.fromCold}) 比例选取 + 4项约束优化`,
        disclaimer: '本算法基于历史数据统计分析，仅供娱乐参考，彩票开奖为独立随机事件，请理性购彩。'
      },
      dataRange: {
        startDate: sorted[0]?.drawDate?.split('T')[0] || '',
        endDate: sorted[sorted.length - 1]?.drawDate?.split('T')[0] || '',
        totalCount: sorted.length
      }
    }
  }

  generateFallback(count) {
    const p = this.params
    const numbers = []
    for (let i = 0; i < count; i++) {
      const reds = []
      while (reds.length < p.frontCount) {
        const n = Math.floor(Math.random() * (p.frontMax - p.frontMin + 1)) + p.frontMin
        if (!reds.includes(n)) reds.push(n)
      }
      reds.sort((a, b) => a - b)
      const blue = Math.floor(Math.random() * (p.backMax - p.backMin + 1)) + p.backMin
      numbers.push({ reds, blue, metadata: { sum: reds.reduce((a, b) => a + b, 0) } })
    }
    return {
      numbers,
      algorithmInfo: {
        name: '随机生成（历史数据不足）',
        description: '历史数据不足10期，暂无法进行算法分析，已改为随机生成。',
        disclaimer: '彩票开奖为独立随机事件，请理性购彩。'
      }
    }
  }
}

export default AcademicEngine
