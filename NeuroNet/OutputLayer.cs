using System;

namespace Mars.NeuroNet
{
    class OutputLayer : Layer
    {
        public OutputLayer(int non, int nopn, NeuronType nt, string type) : base(non, nopn, nt, type) { }

        // прямой проход
        public override void Recognize(Network net, Layer nextLayer)
        {
            double max = neurons[0].Output;

            for (int i = 1; i < neurons.Length; i++)
                if (neurons[i].Output > max)
                    max = neurons[i].Output;

            double sum = 0; // переменная для хранения суммы экспонент
            double[] expValues = new double[neurons.Length]; // массив для временного хранения экспонент выходных значений


            for (int i = 0; i < neurons.Length; i++)
            {
                expValues[i] = Math.Exp(neurons[i].Output - max); // вычитаем максимальное значение перед вычислением экспоненты
                sum += expValues[i]; // накапливаем сумму всех экспонент

            }

            for (int i = 0; i < neurons.Length; i++)
                net.Fact[i] = expValues[i] / sum; // нормализуем полученные значения
        }

        // обратный проход
        public override double[] BackwardsPass(double[] errors)
        {
            double[] gr_sum = new double[numOfPrevNeurons];

            // вычисление градиентных сумм выходного слоя 
            for (int j = 0; j < numOfPrevNeurons; j++)
            {
                double sum = 0;
                for (int k = 0; k < numOfNeurons; k++)
                    sum += neurons[k].Weights[j + 1] * errors[k];

                gr_sum[j] = sum;
            }

            // цикл коррекции синаптических весов
            for (int i = 0; i < numOfNeurons; i++)
                for (int n = 0; n < numOfPrevNeurons + 1; n++)
                {
                    double delta_w;
                    if (n == 0) // если порог
                        delta_w = momentum * lastDeltaWeights[i, 0] + learningRate * errors[i];
                    else
                        delta_w = momentum * lastDeltaWeights[i, n] + learningRate * neurons[i].Inputs[n - 1] * errors[i];
                    lastDeltaWeights[i, n] = delta_w;
                    neurons[i].Weights[n] += delta_w; // коррекция весов
                }
            return gr_sum;
        }
    }
}
